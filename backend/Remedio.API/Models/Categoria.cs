namespace Remedio.API.Models;

/// <summary>
/// Categoria farmacológica do medicamento (ex: Analgésico, Antibiótico).
/// </summary>
public class Categoria
{
    public int IdCategoria { get; set; }
    public string Nome { get; set; } = string.Empty;

    // Navigation
    public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
}
