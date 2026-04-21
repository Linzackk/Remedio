namespace Remedio.API.Models;

/// <summary>
/// Representa uma farmácia cliente cadastrada no sistema de autoatendimento.
/// </summary>
public class Farmacia
{
    public int IdFarmacia { get; set; }
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
