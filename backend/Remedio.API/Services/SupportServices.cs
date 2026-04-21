using System.Text;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services.Interfaces;

namespace Remedio.API.Services;

// ── NF-e MOCK ─────────────────────────────────────────────────────────────────
/// <summary>
/// Simulação (mock) da emissão de Nota Fiscal Eletrônica.
/// Em produção, substituir pela integração real com SEFAZ via certificado digital.
/// </summary>
public class NfeService : INfeService
{
    public Task<NotaFiscal> EmitirAsync(Pedido pedido)
    {
        var numero = $"NFE-{DateTime.UtcNow:yyyyMMdd}-{pedido.IdPedido:D6}";
        var chave = Guid.NewGuid().ToString("N").ToUpper();

        var xml = GerarXmlMock(pedido, numero, chave);

        var nota = new NotaFiscal
        {
            IdPedido = pedido.IdPedido,
            Numero = numero,
            ChaveAcesso = chave,
            XmlConteudo = xml,
            Status = StatusNfe.Autorizada,
            EmitidaEm = DateTime.UtcNow,
            ValorTotal = pedido.ValorTotal - pedido.DescontoAplicado
        };

        return Task.FromResult(nota);
    }

    private static string GerarXmlMock(Pedido pedido, string numero, string chave)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<nfeProc xmlns=\"http://www.portalfiscal.inf.br/nfe\">");
        sb.AppendLine("  <NFe>");
        sb.AppendLine("    <infNFe>");
        sb.AppendLine($"      <ide><nNF>{numero}</nNF><dhEmi>{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}</dhEmi></ide>");
        sb.AppendLine($"      <emit><CNPJ>00000000000000</CNPJ><xNome>REMEDIO DISTRIBUIDORA LTDA</xNome></emit>");
        sb.AppendLine($"      <dest><CNPJ>{pedido.Farmacia?.Cnpj ?? "00000000000000"}</CNPJ><xNome>{pedido.Farmacia?.RazaoSocial ?? "-"}</xNome></dest>");
        sb.AppendLine("      <det>");
        foreach (var item in pedido.Itens)
            sb.AppendLine($"        <prod><xProd>{item.Medicamento?.Nome}</xProd><qCom>{item.Quantidade}</qCom><vUnCom>{item.PrecoUnitario}</vUnCom></prod>");
        sb.AppendLine("      </det>");
        sb.AppendLine($"      <total><vNF>{pedido.ValorTotal - pedido.DescontoAplicado}</vNF></total>");
        sb.AppendLine("    </infNFe>");
        sb.AppendLine("  </NFe>");
        sb.AppendLine($"  <protNFe><chNFe>{chave}</chNFe><xMotivo>Autorizado o uso da NF-e (MOCK)</xMotivo></protNFe>");
        sb.AppendLine("</nfeProc>");
        return sb.ToString();
    }
}

// ── AUDITORIA ─────────────────────────────────────────────────────────────────
public class AuditoriaService : IAuditoriaService
{
    private readonly IAuditoriaRepository _repo;

    public AuditoriaService(IAuditoriaRepository repo) => _repo = repo;

    public async Task RegistrarAsync(int idUsuario, string entidade, int entidadeId,
        string acao, string? valorAnterior, string? valorNovo, string ipOrigem)
    {
        var log = new AuditoriaLog
        {
            IdUsuario = idUsuario,
            Entidade = entidade,
            EntidadeId = entidadeId,
            Acao = acao,
            ValorAnterior = valorAnterior,
            ValorNovo = valorNovo,
            IpOrigem = ipOrigem,
            OcorridoEm = DateTime.UtcNow
        };
        await _repo.RegistrarAsync(log);
    }

    public async Task<IEnumerable<AuditoriaResponseDto>> GetByEntidadeAsync(string entidade, int entidadeId)
    {
        var logs = await _repo.GetByEntidadeAsync(entidade, entidadeId);
        return logs.Select(MapToDto);
    }

    public async Task<PagedResultDto<AuditoriaResponseDto>> GetAllAsync(int pagina, int tamanho)
    {
        var logs = await _repo.GetAllPagedAsync(pagina, tamanho);
        return new PagedResultDto<AuditoriaResponseDto>(
            logs.Select(MapToDto).ToList(), 0, pagina, tamanho, 0);
    }

    private static AuditoriaResponseDto MapToDto(AuditoriaLog a) =>
        new(a.IdAuditoria, a.Usuario?.Nome ?? "-", a.Entidade, a.EntidadeId,
            a.Acao, a.ValorAnterior, a.ValorNovo, a.IpOrigem, a.OcorridoEm);
}

// ── FARMACIA ──────────────────────────────────────────────────────────────────
public class FarmaciaService : IFarmaciaService
{
    private readonly IFarmaciaRepository _repo;
    private readonly IAuditoriaService _auditoria;

    public FarmaciaService(IFarmaciaRepository repo, IAuditoriaService auditoria)
    {
        _repo = repo;
        _auditoria = auditoria;
    }

    public async Task<IEnumerable<FarmaciaResponseDto>> GetAllAsync()
    {
        var farmacias = await _repo.GetAllAsync();
        return farmacias.Select(MapToDto);
    }

    public async Task<FarmaciaResponseDto> GetByIdAsync(int id)
    {
        var farmacia = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Farmácia não encontrada.");
        return MapToDto(farmacia);
    }

    public async Task<FarmaciaResponseDto> CreateAsync(CreateFarmaciaDto dto, int idUsuario)
    {
        if (await _repo.GetByCnpjAsync(dto.Cnpj) is not null)
            throw new InvalidOperationException("CNPJ já cadastrado.");

        var farmacia = new Farmacia
        {
            RazaoSocial = dto.RazaoSocial,
            NomeFantasia = dto.NomeFantasia,
            Cnpj = dto.Cnpj,
            Email = dto.Email,
            Telefone = dto.Telefone ?? "",
            Endereco = dto.Endereco ?? "",
            Cidade = dto.Cidade ?? "",
            Estado = dto.Estado ?? "",
            Cep = dto.Cep ?? ""
        };

        await _repo.AddAsync(farmacia);
        await _repo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Farmacia", farmacia.IdFarmacia,
            "Criada", null, farmacia.RazaoSocial, "system");

        return MapToDto(farmacia);
    }

    public async Task DesativarAsync(int id, int idUsuario)
    {
        var farmacia = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Farmácia não encontrada.");

        farmacia.Ativa = false;
        await _repo.UpdateAsync(farmacia);
        await _repo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idUsuario, "Farmacia", id, "Desativada", "Ativa", "Inativa", "system");
    }

    private static FarmaciaResponseDto MapToDto(Farmacia f) =>
        new(f.IdFarmacia, f.RazaoSocial, f.NomeFantasia, f.Cnpj,
            f.Email, f.Telefone, f.Cidade, f.Estado, f.Ativa);
}
