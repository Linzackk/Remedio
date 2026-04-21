namespace Remedio.API.Models;

/// <summary>
/// Nota Fiscal Eletrônica emitida automaticamente na expedição (mock SEFAZ/ANVISA).
/// </summary>
public class NotaFiscal
{
    public int IdNotaFiscal { get; set; }
    public int IdPedido { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string ChaveAcesso { get; set; } = string.Empty;
    public string XmlConteudo { get; set; } = string.Empty;
    public StatusNfe Status { get; set; } = StatusNfe.Emitida;
    public DateTime EmitidaEm { get; set; } = DateTime.UtcNow;
    public decimal ValorTotal { get; set; }

    // Navigation
    public Pedido? Pedido { get; set; }
}

public enum StatusNfe
{
    Emitida = 1,
    Autorizada = 2,
    Cancelada = 3,
    Rejeitada = 4
}

/// <summary>
/// Log imutável de auditoria — registra toda alteração de quantidade ou status na cadeia.
/// Nunca é deletado ou alterado; apenas inserido (append-only).
/// </summary>
public class AuditoriaLog
{
    public long IdAuditoria { get; set; }
    public int IdUsuario { get; set; }
    public string Entidade { get; set; } = string.Empty;
    public int EntidadeId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNovo { get; set; }
    public string IpOrigem { get; set; } = string.Empty;
    public DateTime OcorridoEm { get; set; } = DateTime.UtcNow;

    // Navigation
    public Usuario? Usuario { get; set; }
}
