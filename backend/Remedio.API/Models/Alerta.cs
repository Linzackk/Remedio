namespace Remedio.API.Models;

/// <summary>
/// Alerta gerado automaticamente para estoque crítico ou proximidade de vencimento.
/// </summary>
public class Alerta
{
    public int IdAlerta { get; set; }
    public int IdMedicamento { get; set; }
    public TipoAlerta Tipo { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvidoEm { get; set; }

    // Navigation
    public Medicamento? Medicamento { get; set; }
}

public enum TipoAlerta
{
    EstoqueBaixo = 1,
    ValidadeProxima = 2,
    Vencido = 3
}
