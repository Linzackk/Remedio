using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services.Interfaces;

namespace Remedio.API.Services;

// ── MEDICAMENTO ───────────────────────────────────────────────────────────────
public class MedicamentoService : IMedicamentoService
{
    private readonly IMedicamentoRepository _repo;
    private readonly IEstoqueRepository _estoqueRepo;
    private readonly IAuditoriaService _auditoria;

    public MedicamentoService(IMedicamentoRepository repo, IEstoqueRepository estoqueRepo, IAuditoriaService auditoria)
    {
        _repo = repo;
        _estoqueRepo = estoqueRepo;
        _auditoria = auditoria;
    }

    public async Task<IEnumerable<MedicamentoResponseDto>> GetAllAsync()
    {
        var medicamentos = await _repo.GetAllComEstoqueAsync();
        return medicamentos.Select(MapToDto);
    }

    public async Task<MedicamentoResponseDto> GetByIdAsync(int id)
    {
        var medicamento = await _repo.GetByIdComEstoqueAsync(id)
            ?? throw new KeyNotFoundException($"Medicamento {id} não encontrado.");
        return MapToDto(medicamento);
    }

    public async Task<MedicamentoResponseDto> CreateAsync(CreateMedicamentoDto dto, int idUsuario)
    {
        if (dto.Validade <= DateTime.UtcNow)
            throw new InvalidOperationException("A data de validade deve ser futura.");

        var medicamento = new Medicamento
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Dosagem = dto.Dosagem,
            Fabricante = dto.Fabricante,
            Lote = dto.Lote,
            Validade = dto.Validade,
            IdCategoria = dto.IdCategoria,
            PrecoUnitario = dto.PrecoUnitario
        };

        await _repo.AddAsync(medicamento);
        await _repo.SaveChangesAsync();

        var estoque = new Estoque
        {
            IdMedicamento = medicamento.IdMedicamento,
            Quantidade = dto.QuantidadeInicial,
            EstoqueMinimo = dto.EstoqueMinimo
        };
        await _estoqueRepo.AddAsync(estoque);
        await _estoqueRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Medicamento", medicamento.IdMedicamento,
            "Criado", null, medicamento.Nome, "system");

        return await GetByIdAsync(medicamento.IdMedicamento);
    }

    public async Task<MedicamentoResponseDto> UpdateAsync(int id, UpdateMedicamentoDto dto, int idUsuario)
    {
        var medicamento = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Medicamento {id} não encontrado.");

        var anterior = medicamento.Nome;

        if (dto.Nome is not null) medicamento.Nome = dto.Nome;
        if (dto.Descricao is not null) medicamento.Descricao = dto.Descricao;
        if (dto.Dosagem is not null) medicamento.Dosagem = dto.Dosagem;
        if (dto.Fabricante is not null) medicamento.Fabricante = dto.Fabricante;
        if (dto.Lote is not null) medicamento.Lote = dto.Lote;
        if (dto.Validade.HasValue) medicamento.Validade = dto.Validade.Value;
        if (dto.IdCategoria.HasValue) medicamento.IdCategoria = dto.IdCategoria.Value;
        if (dto.PrecoUnitario.HasValue) medicamento.PrecoUnitario = dto.PrecoUnitario.Value;

        await _repo.UpdateAsync(medicamento);
        await _repo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Medicamento", id,
            "Atualizado", anterior, medicamento.Nome, "system");

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id, int idUsuario)
    {
        var medicamento = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Medicamento {id} não encontrado.");

        medicamento.Ativo = false;
        await _repo.UpdateAsync(medicamento);
        await _repo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Medicamento", id,
            "Desativado", "Ativo", "Inativo", "system");
    }

    public async Task<IEnumerable<AlertaResponseDto>> GetAlertasVencimentoAsync()
    {
        var proximos = await _repo.GetVencidosOuProximosAsync(30);
        return proximos.Select(m => new AlertaResponseDto(
            0, m.IdMedicamento, m.Nome, m.Lote,
            m.Validade < DateTime.UtcNow ? "Vencido" : "ValidadeProxima",
            m.Validade < DateTime.UtcNow
                ? $"{m.Nome} está VENCIDO desde {m.Validade:dd/MM/yyyy}."
                : $"{m.Nome} vence em {m.Validade:dd/MM/yyyy} ({(m.Validade - DateTime.UtcNow).Days} dias).",
            true, DateTime.UtcNow
        ));
    }

    private static MedicamentoResponseDto MapToDto(Medicamento m) =>
        new(m.IdMedicamento, m.Nome, m.Descricao, m.Dosagem, m.Fabricante,
            m.Lote, m.Validade, m.Categoria?.Nome ?? "-", m.PrecoUnitario,
            m.Ativo, m.Estoque?.Quantidade ?? 0);
}

// ── ESTOQUE ───────────────────────────────────────────────────────────────────
public class EstoqueService : IEstoqueService
{
    private readonly IEstoqueRepository _estoqueRepo;
    private readonly IMedicamentoRepository _medRepo;
    private readonly IAlertaRepository _alertaRepo;
    private readonly IAuditoriaService _auditoria;

    public EstoqueService(IEstoqueRepository estoqueRepo, IMedicamentoRepository medRepo,
        IAlertaRepository alertaRepo, IAuditoriaService auditoria)
    {
        _estoqueRepo = estoqueRepo;
        _medRepo = medRepo;
        _alertaRepo = alertaRepo;
        _auditoria = auditoria;
    }

    public async Task<IEnumerable<EstoqueResponseDto>> GetAllAsync()
    {
        var estoques = await _estoqueRepo.GetAllAsync();
        // reload with includes
        var resultado = new List<EstoqueResponseDto>();
        foreach (var e in estoques)
        {
            var est = await _estoqueRepo.GetByMedicamentoIdAsync(e.IdMedicamento);
            if (est is not null) resultado.Add(MapToDto(est));
        }
        return resultado;
    }

    public async Task<EstoqueResponseDto> GetByMedicamentoAsync(int idMedicamento)
    {
        var estoque = await _estoqueRepo.GetByMedicamentoIdAsync(idMedicamento)
            ?? throw new KeyNotFoundException("Estoque não encontrado.");
        return MapToDto(estoque);
    }

    public async Task<EstoqueResponseDto> AjustarEstoqueAsync(AjusteEstoqueDto dto, int idUsuario)
    {
        var estoque = await _estoqueRepo.GetByMedicamentoIdAsync(dto.IdMedicamento)
            ?? throw new KeyNotFoundException("Estoque não encontrado.");

        var anterior = estoque.Quantidade;
        int delta = dto.Tipo == TipoMovimentacao.Entrada ? dto.Quantidade : -dto.Quantidade;

        await _estoqueRepo.AtualizarQuantidadeAsync(dto.IdMedicamento, delta);
        await _estoqueRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Estoque", estoque.IdEstoque,
            dto.Tipo.ToString(), anterior.ToString(), estoque.Quantidade.ToString(), "system");

        await VerificarEGerarAlertasAsync();

        return await GetByMedicamentoAsync(dto.IdMedicamento);
    }

    public async Task<IEnumerable<EstoqueResponseDto>> GetAbaixoDoMinimoAsync()
    {
        var estoques = await _estoqueRepo.GetAbaixoDoMinimoAsync();
        return estoques.Select(MapToDto);
    }

    public async Task VerificarEGerarAlertasAsync()
    {
        var abaixoMinimo = await _estoqueRepo.GetAbaixoDoMinimoAsync();
        foreach (var estoque in abaixoMinimo)
        {
            var alertasExistentes = await _alertaRepo.GetByMedicamentoAsync(estoque.IdMedicamento);
            var jaTemAlerta = alertasExistentes.Any(a => a.Tipo == TipoAlerta.EstoqueBaixo && a.Ativo);
            if (!jaTemAlerta)
            {
                await _alertaRepo.AddAsync(new Alerta
                {
                    IdMedicamento = estoque.IdMedicamento,
                    Tipo = TipoAlerta.EstoqueBaixo,
                    Mensagem = $"Estoque de '{estoque.Medicamento?.Nome}' está abaixo do mínimo ({estoque.Quantidade}/{estoque.EstoqueMinimo})."
                });
            }
        }
        await _alertaRepo.SaveChangesAsync();
    }

    private static EstoqueResponseDto MapToDto(Estoque e) =>
        new(e.IdEstoque, e.IdMedicamento, e.Medicamento?.Nome ?? "-",
            e.Medicamento?.Lote ?? "-", e.Medicamento?.Validade ?? DateTime.MinValue,
            e.Quantidade, e.EstoqueMinimo, e.Quantidade <= e.EstoqueMinimo, e.AtualizadoEm);
}

// ── ALERTA ────────────────────────────────────────────────────────────────────
public class AlertaService : IAlertaService
{
    private readonly IAlertaRepository _repo;
    private readonly IAuditoriaService _auditoria;

    public AlertaService(IAlertaRepository repo, IAuditoriaService auditoria)
    {
        _repo = repo;
        _auditoria = auditoria;
    }

    public async Task<IEnumerable<AlertaResponseDto>> GetAtivosAsync()
    {
        var alertas = await _repo.GetAtivosAsync();
        return alertas.Select(a => new AlertaResponseDto(
            a.IdAlerta, a.IdMedicamento, a.Medicamento?.Nome ?? "-",
            a.Medicamento?.Lote ?? "-", a.Tipo.ToString(), a.Mensagem, a.Ativo, a.CriadoEm));
    }

    public async Task ResolverAlertaAsync(int idAlerta, int idUsuario)
    {
        await _repo.DesativarAlertaAsync(idAlerta);
        await _repo.SaveChangesAsync();
        await _auditoria.RegistrarAsync(idUsuario, "Alerta", idAlerta, "Resolvido", "Ativo", "Resolvido", "system");
    }
}
