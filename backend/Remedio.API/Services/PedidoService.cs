using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services.Interfaces;

namespace Remedio.API.Services;

/// <summary>
/// Orquestra o ciclo completo de um pedido:
/// criação → reserva de estoque → atualização de status → emissão NF-e.
/// </summary>
public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepo;
    private readonly IEstoqueRepository _estoqueRepo;
    private readonly IMedicamentoRepository _medRepo;
    private readonly IFarmaciaRepository _farmaciaRepo;
    private readonly INfeService _nfeService;
    private readonly IAuditoriaService _auditoria;
    private readonly IEstoqueService _estoqueService;

    public PedidoService(
        IPedidoRepository pedidoRepo,
        IEstoqueRepository estoqueRepo,
        IMedicamentoRepository medRepo,
        IFarmaciaRepository farmaciaRepo,
        INfeService nfeService,
        IAuditoriaService auditoria,
        IEstoqueService estoqueService)
    {
        _pedidoRepo = pedidoRepo;
        _estoqueRepo = estoqueRepo;
        _medRepo = medRepo;
        _farmaciaRepo = farmaciaRepo;
        _nfeService = nfeService;
        _auditoria = auditoria;
        _estoqueService = estoqueService;
    }

    public async Task<PedidoResponseDto> CreateAsync(CreatePedidoDto dto, int idUsuario)
    {
        var farmacia = await _farmaciaRepo.GetByIdAsync(dto.IdFarmacia)
            ?? throw new KeyNotFoundException("Farmácia não encontrada.");

        if (!farmacia.Ativa)
            throw new InvalidOperationException("Farmácia inativa não pode realizar pedidos.");

        // Valida e reserva estoque para cada item
        var itensPedido = new List<ItemPedido>();
        decimal valorTotal = 0;

        foreach (var itemDto in dto.Itens)
        {
            var medicamento = await _medRepo.GetByIdComEstoqueAsync(itemDto.IdMedicamento)
                ?? throw new KeyNotFoundException($"Medicamento {itemDto.IdMedicamento} não encontrado.");

            if (!medicamento.Ativo)
                throw new InvalidOperationException($"Medicamento '{medicamento.Nome}' está inativo.");

            if (medicamento.Validade <= DateTime.UtcNow)
                throw new InvalidOperationException($"Medicamento '{medicamento.Nome}' está vencido.");

            var estoque = medicamento.Estoque
                ?? throw new InvalidOperationException($"Estoque do medicamento '{medicamento.Nome}' não configurado.");

            if (estoque.Quantidade < itemDto.Quantidade)
                throw new InvalidOperationException(
                    $"Estoque insuficiente para '{medicamento.Nome}'. Disponível: {estoque.Quantidade}, solicitado: {itemDto.Quantidade}.");

            itensPedido.Add(new ItemPedido
            {
                IdMedicamento = itemDto.IdMedicamento,
                Quantidade = itemDto.Quantidade,
                PrecoUnitario = medicamento.PrecoUnitario
            });

            valorTotal += medicamento.PrecoUnitario * itemDto.Quantidade;
        }

        // Persiste pedido
        var pedido = new Pedido
        {
            IdFarmacia = dto.IdFarmacia,
            IdUsuario = idUsuario,
            Status = StatusPedido.Pendente,
            ValorTotal = valorTotal,
            Observacao = dto.Observacao,
            Itens = itensPedido
        };

        await _pedidoRepo.AddAsync(pedido);
        await _pedidoRepo.SaveChangesAsync();

        // Debita estoque
        foreach (var item in itensPedido)
        {
            await _estoqueRepo.AtualizarQuantidadeAsync(item.IdMedicamento, -item.Quantidade);
        }
        await _estoqueRepo.SaveChangesAsync();

        // Gera alertas se necessário
        await _estoqueService.VerificarEGerarAlertasAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Pedido", pedido.IdPedido,
            "Criado", null, $"Pedido #{pedido.IdPedido} - R${valorTotal:F2}", "system");

        // Busca sem validação de acesso — o próprio usuário acabou de criar o pedido
        var pedidoCriado = await _pedidoRepo.GetByIdComItensAsync(pedido.IdPedido)
            ?? throw new KeyNotFoundException("Pedido não encontrado após criação.");
        return MapToDto(pedidoCriado);
    }

    public async Task<PedidoResponseDto> GetByIdAsync(int id, int idUsuario, string perfil)
    {
        var pedido = await _pedidoRepo.GetByIdComItensAsync(id)
            ?? throw new KeyNotFoundException("Pedido não encontrado.");

        // Farmácias só visualizam pedidos que elas mesmas criaram (pelo IdUsuario do token)
        if (perfil == "FARMACIA" && pedido.IdUsuario != idUsuario)
            throw new UnauthorizedAccessException("Acesso negado a este pedido.");

        return MapToDto(pedido);
    }

    public async Task<PagedResultDto<PedidoResponseDto>> GetByFarmaciaAsync(int idFarmacia, int pagina, int tamanho)
    {
        var pedidos = await _pedidoRepo.GetByFarmaciaAsync(idFarmacia, pagina, tamanho);
        var total = await _pedidoRepo.CountByFarmaciaAsync(idFarmacia);
        var totalPaginas = (int)Math.Ceiling((double)total / tamanho);

        return new PagedResultDto<PedidoResponseDto>(
            pedidos.Select(MapToDto).ToList(), total, pagina, tamanho, totalPaginas);
    }

    public async Task<PagedResultDto<PedidoResponseDto>> GetAllAsync(int pagina, int tamanho)
    {
        var pedidos = await _pedidoRepo.GetAllPagedAsync(pagina, tamanho);
        var total = await _pedidoRepo.CountAllAsync();
        var totalPaginas = (int)Math.Ceiling((double)total / tamanho);

        return new PagedResultDto<PedidoResponseDto>(
            pedidos.Select(MapToDto).ToList(), total, pagina, tamanho, totalPaginas);
    }

    public async Task<PedidoResponseDto> AtualizarStatusAsync(int id, AtualizarStatusPedidoDto dto, int idUsuario)
    {
        var pedido = await _pedidoRepo.GetByIdComItensAsync(id)
            ?? throw new KeyNotFoundException("Pedido não encontrado.");

        ValidarTransicaoStatus(pedido.Status, dto.NovoStatus);

        var statusAnterior = pedido.Status;
        pedido.Status = dto.NovoStatus;
        pedido.AtualizadoEm = DateTime.UtcNow;

        // Se cancelado, devolve estoque
        if (dto.NovoStatus == StatusPedido.Cancelado)
        {
            foreach (var item in pedido.Itens)
                await _estoqueRepo.AtualizarQuantidadeAsync(item.IdMedicamento, item.Quantidade);
            await _estoqueRepo.SaveChangesAsync();
        }

        await _pedidoRepo.UpdateAsync(pedido);
        await _pedidoRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Pedido", id,
            "StatusAtualizado", statusAnterior.ToString(), dto.NovoStatus.ToString(), "system");

        return MapToDto(pedido);
    }

    public async Task<PedidoResponseDto> AplicarDescontoAsync(int id, AplicarDescontoDto dto, int idUsuario)
    {
        var pedido = await _pedidoRepo.GetByIdComItensAsync(id)
            ?? throw new KeyNotFoundException("Pedido não encontrado.");

        if (pedido.Status != StatusPedido.Pendente && pedido.Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("Desconto só pode ser aplicado em pedidos pendentes ou confirmados.");

        var valorDesconto = pedido.ValorTotal * (dto.PercentualDesconto / 100);
        pedido.DescontoAplicado = valorDesconto;
        pedido.AtualizadoEm = DateTime.UtcNow;

        await _pedidoRepo.UpdateAsync(pedido);
        await _pedidoRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Pedido", id,
            "DescontoAplicado", "0", $"{dto.PercentualDesconto}% - {dto.Justificativa}", "system");

        return MapToDto(pedido);
    }

    public async Task<NotaFiscalResponseDto> EmitirNotaFiscalAsync(int idPedido, int idUsuario)
    {
        var pedido = await _pedidoRepo.GetByIdComItensAsync(idPedido)
            ?? throw new KeyNotFoundException("Pedido não encontrado.");

        if (pedido.Status != StatusPedido.Expedido && pedido.Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("NF-e só pode ser emitida para pedidos confirmados ou expedidos.");

        if (pedido.NotaFiscal is not null)
            throw new InvalidOperationException("NF-e já emitida para este pedido.");

        var nota = await _nfeService.EmitirAsync(pedido);
        pedido.NotaFiscal = nota;
        pedido.NumeroNfe = nota.Numero;

        await _pedidoRepo.UpdateAsync(pedido);
        await _pedidoRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Pedido", idPedido,
            "NFeEmitida", null, nota.Numero, "system");

        return new NotaFiscalResponseDto(nota.IdNotaFiscal, nota.IdPedido, nota.Numero,
            nota.ChaveAcesso, nota.Status.ToString(), nota.EmitidaEm, nota.ValorTotal, nota.XmlConteudo);
    }

    // ── PRIVADOS ──────────────────────────────────────────────────────────────
    private static void ValidarTransicaoStatus(StatusPedido atual, StatusPedido novo)
    {
        var transicoesValidas = new Dictionary<StatusPedido, List<StatusPedido>>
        {
            [StatusPedido.Pendente]    = [StatusPedido.Confirmado, StatusPedido.Cancelado],
            [StatusPedido.Confirmado]  = [StatusPedido.EmSeparacao, StatusPedido.Cancelado],
            [StatusPedido.EmSeparacao] = [StatusPedido.Expedido],
            [StatusPedido.Expedido]    = [StatusPedido.Entregue],
            [StatusPedido.Entregue]    = [],
            [StatusPedido.Cancelado]   = []
        };

        if (!transicoesValidas.TryGetValue(atual, out var permitidos) || !permitidos.Contains(novo))
            throw new InvalidOperationException(
                $"Transição de status inválida: {atual} → {novo}.");
    }

    private static PedidoResponseDto MapToDto(Pedido p) =>
        new(p.IdPedido,
            p.Farmacia?.NomeFantasia ?? "-",
            p.Farmacia?.Cnpj ?? "-",
            p.Status,
            p.CriadoEm,
            p.ValorTotal,
            p.DescontoAplicado,
            p.ValorTotal - p.DescontoAplicado,
            p.NumeroNfe,
            p.Itens.Select(i => new ItemPedidoResponseDto(
                i.IdItemPedido, i.IdMedicamento,
                i.Medicamento?.Nome ?? "-", i.Medicamento?.Lote ?? "-",
                i.Quantidade, i.PrecoUnitario, i.Subtotal)).ToList());
}
