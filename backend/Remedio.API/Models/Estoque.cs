namespace Remedio.API.Models;

/// <summary>
/// Controla a quantidade disponível de cada medicamento no armazém em tempo real.
/// </summary>
public class Estoque
{
    public int IdEstoque { get; set; }
    public int IdMedicamento { get; set; }
    public int Quantidade { get; set; }
    public int EstoqueMinimo { get; set; } = 0;
    public DateTime DataEntrada { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    // Navigation
    public Medicamento? Medicamento { get; set; }
}
