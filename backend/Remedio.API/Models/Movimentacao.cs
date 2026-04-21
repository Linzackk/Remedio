namespace Remedio.API.Models;

/// <summary>
/// Registra cada entrada ou saída de medicamentos, garantindo rastreabilidade total.
/// </summary>
public class Movimentacao
{
    public int IdMovimentacao { get; set; }
    public int IdMedicamento { get; set; }
    public int IdUsuario { get; set; }
    public TipoMovimentacao Tipo { get; set; }
    public int Quantidade { get; set; }
    public string? Observacao { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;

    // Navigation
    public Medicamento? Medicamento { get; set; }
    public Usuario? Usuario { get; set; }
}

public enum TipoMovimentacao
{
    Entrada = 1,
    Saida = 2,
    Vencimento = 3,
    Ajuste = 4
}
