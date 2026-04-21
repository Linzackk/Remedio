using System.ComponentModel.DataAnnotations;

namespace Remedio.API.DTOs;

public record LoginRequestDto(
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Senha
);

public record LoginResponseDto(
    string Token,
    string NomeUsuario,
    string Perfil,
    DateTime Expiracao
);

public record RegisterUsuarioDto(
    [Required][MaxLength(100)] string Nome,
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Senha,
    [Required] int IdPerfil,
    int? IdFarmacia
);

public record UsuarioResponseDto(
    int IdUsuario,
    string Nome,
    string Email,
    string Perfil,
    bool Ativo,
    DateTime CriadoEm
);
