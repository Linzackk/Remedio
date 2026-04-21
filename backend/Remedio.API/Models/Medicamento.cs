namespace Remedio.API.Models;

/// <summary>
/// Representa um medicamento cadastrado na distribuidora com controle de lote e validade.
/// </summary>
public class Medicamento
{
    public int IdMedicamento { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? Dosagem { get; set; }
    public string? Fabricante { get; set; }
    public string Lote { get; set; } = string.Empty;
    public DateTime Validade { get; set; }
    public int IdCategoria { get; set; }
    public decimal PrecoUnitario { get; set; }
    public bool Ativo { get; set; } = true;

    // Navigation
    public Categoria? Categoria { get; set; }
    public Estoque? Estoque { get; set; }
    public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
    public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
}
