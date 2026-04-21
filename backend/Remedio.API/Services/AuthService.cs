using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services.Interfaces;

namespace Remedio.API.Services;

/// <summary>
/// Gerencia autenticação JWT e cadastro de usuários com bcrypt.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IConfiguration _config;
    private readonly IAuditoriaService _auditoria;

    public AuthService(IUsuarioRepository usuarioRepo, IConfiguration config, IAuditoriaService auditoria)
    {
        _usuarioRepo = usuarioRepo;
        _config = config;
        _auditoria = auditoria;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var usuario = await _usuarioRepo.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Credenciais inválidas.");

        if (!usuario.Ativo)
            throw new UnauthorizedAccessException("Usuário inativo.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        var token = GerarToken(usuario);
        var expiracao = DateTime.UtcNow.AddHours(8);

        return new LoginResponseDto(token, usuario.Nome, usuario.Perfil!.Nome, expiracao);
    }

    public async Task<UsuarioResponseDto> RegisterAsync(RegisterUsuarioDto dto)
    {
        if (await _usuarioRepo.EmailExisteAsync(dto.Email))
            throw new InvalidOperationException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            IdPerfil = dto.IdPerfil,
            Ativo = true
        };

        await _usuarioRepo.AddAsync(usuario);
        await _usuarioRepo.SaveChangesAsync();

        return new UsuarioResponseDto(usuario.IdUsuario, usuario.Nome, usuario.Email,
            usuario.IdPerfil.ToString(), usuario.Ativo, usuario.CriadoEm);
    }

    public async Task<IEnumerable<UsuarioResponseDto>> GetUsuariosAsync()
    {
        var usuarios = await _usuarioRepo.GetAllAsync();
        return usuarios.Select(u => new UsuarioResponseDto(
            u.IdUsuario, u.Nome, u.Email,
            u.Perfil?.Nome ?? u.IdPerfil.ToString(), u.Ativo, u.CriadoEm));
    }

    public async Task DesativarUsuarioAsync(int idUsuario, int idRequisitante)
    {
        var usuario = await _usuarioRepo.GetByIdAsync(idUsuario)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        usuario.Ativo = false;
        await _usuarioRepo.UpdateAsync(usuario);
        await _usuarioRepo.SaveChangesAsync();

        await _auditoria.RegistrarAsync(idRequisitante, "Usuario", idUsuario,
            "Desativado", "Ativo", "Inativo", "system");
    }

    // ── PRIVADO ───────────────────────────────────────────────────────────────
    private string GerarToken(Usuario usuario)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key não configurada.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Role, usuario.Perfil?.Nome ?? "FARMACIA"),
            new Claim("perfil", usuario.Perfil?.Nome ?? "FARMACIA")
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
