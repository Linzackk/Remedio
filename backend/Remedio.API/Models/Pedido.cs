namespace Remedio.API.Models;

/// <summary>
/// Pedido realizado por uma farmácia cliente pelo portal de autoatendimento.
/// </summary>
public class Pedido
{
    public int IdPedido { get; set; }
    public int IdFarmacia { get; set; }
    public int IdUsuario { get; set; }
    public StatusPedido Status { get; set; } = StatusPedido.Pendente;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal DescontoAplicado { get; set; } = 0;
    public string? NumeroNfe { get; set; }
    public string? Observacao { get; set; }

    // Navigation
    public Farmacia? Farmacia { get; set; }
    public Usuario? Usuario { get; set; }
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public NotaFiscal? NotaFiscal { get; set; }
}

public enum StatusPedido
{
    Pendente = 1,
    Confirmado = 2,
    EmSeparacao = 3,
    Expedido = 4,
    Entregue = 5,
    Cancelado = 6
}

/// <summary>
/// Item individual de um pedido com referência ao medicamento e quantidade.
/// </summary>
public class ItemPedido
{
    public int IdItemPedido { get; set; }
    public int IdPedido { get; set; }
    public int IdMedicamento { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal => Quantidade * PrecoUnitario;

    // Navigation
    public Pedido? Pedido { get; set; }
    public Medicamento? Medicamento { get; set; }
}
