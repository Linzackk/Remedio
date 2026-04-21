namespace Remedio.API.Models;

/// <summary>
/// Representa o perfil de acesso hierárquico de um usuário no sistema.
/// </summary>
public class Perfil
{
    public int IdPerfil { get; set; }
    public string Nome { get; set; } = string.Empty;

    // Navigation
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
