using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services;
using Remedio.API.Services.Interfaces;
using Xunit;

namespace Remedio.Tests.Unit.Services;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepoMock;
    private readonly Mock<IConfiguration> _configMock;
    private readonly Mock<IAuditoriaService> _auditoriaMock;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _usuarioRepoMock = new Mock<IUsuarioRepository>();
        _configMock = new Mock<IConfiguration>();
        _auditoriaMock = new Mock<IAuditoriaService>();

        // Configura JWT válido para todos os testes
        _configMock.Setup(c => c["Jwt:Key"]).Returns("REMEDIO_TEST_KEY_MINIMO_32_CARACTERES_2024!");
        _configMock.Setup(c => c["Jwt:Issuer"]).Returns("Remedio.API");
        _configMock.Setup(c => c["Jwt:Audience"]).Returns("Remedio.Frontend");

        _sut = new AuthService(_usuarioRepoMock.Object, _configMock.Object, _auditoriaMock.Object);
    }

    // ── LOGIN ─────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Login_CredenciaisValidas_RetornaToken")]
    public async Task Login_CredenciaisValidas_RetornaToken()
    {
        // Arrange
        var usuario = new UsuarioBuilder()
            .ComEmail("admin@remedio.com")
            .Build();
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword("senha123");
        usuario.Perfil = new Perfil { IdPerfil = 1, Nome = "ADMIN" };

        _usuarioRepoMock.Setup(r => r.GetByEmailAsync("admin@remedio.com"))
            .ReturnsAsync(usuario);

        var dto = new LoginRequestDto("admin@remedio.com", "senha123");

        // Act
        var result = await _sut.LoginAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.Perfil.Should().Be("ADMIN");
        result.NomeUsuario.Should().Be(usuario.Nome);
        result.Expiracao.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact(DisplayName = "Login_EmailNaoExiste_LancaUnauthorized")]
    public async Task Login_EmailNaoExiste_LancaUnauthorized()
    {
        // Arrange
        _usuarioRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((Usuario?)null);

        var dto = new LoginRequestDto("naoexiste@remedio.com", "senha123");

        // Act
        var act = () => _sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Credenciais inválidas.");
    }

    [Fact(DisplayName = "Login_SenhaErrada_LancaUnauthorized")]
    public async Task Login_SenhaErrada_LancaUnauthorized()
    {
        // Arrange
        var usuario = new UsuarioBuilder().ComEmail("admin@remedio.com").Build();
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword("senhaCorreta");
        usuario.Perfil = new Perfil { IdPerfil = 1, Nome = "ADMIN" };

        _usuarioRepoMock.Setup(r => r.GetByEmailAsync("admin@remedio.com"))
            .ReturnsAsync(usuario);

        var dto = new LoginRequestDto("admin@remedio.com", "senhaErrada");

        // Act
        var act = () => _sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Credenciais inválidas.");
    }

    [Fact(DisplayName = "Login_UsuarioInativo_LancaUnauthorized")]
    public async Task Login_UsuarioInativo_LancaUnauthorized()
    {
        // Arrange
        var usuario = new UsuarioBuilder().Inativo().Build();
        usuario.Perfil = new Perfil { IdPerfil = 1, Nome = "ADMIN" };

        _usuarioRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(usuario);

        var dto = new LoginRequestDto("teste@remedio.com", "senha123");

        // Act
        var act = () => _sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Usuário inativo.");
    }

    // ── REGISTER ──────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Register_DadosValidos_CriaUsuario")]
    public async Task Register_DadosValidos_CriaUsuario()
    {
        // Arrange
        _usuarioRepoMock.Setup(r => r.EmailExisteAsync(It.IsAny<string>())).ReturnsAsync(false);
        _usuarioRepoMock.Setup(r => r.AddAsync(It.IsAny<Usuario>()))
            .ReturnsAsync((Usuario u) => u);
        _usuarioRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new RegisterUsuarioDto("Novo Usuário", "novo@remedio.com", "senha123", 2, null);

        // Act
        var result = await _sut.RegisterAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be("novo@remedio.com");
        result.Nome.Should().Be("Novo Usuário");
        _usuarioRepoMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Once);
    }

    [Fact(DisplayName = "Register_EmailDuplicado_LancaInvalidOperation")]
    public async Task Register_EmailDuplicado_LancaInvalidOperation()
    {
        // Arrange
        _usuarioRepoMock.Setup(r => r.EmailExisteAsync("duplicado@remedio.com")).ReturnsAsync(true);

        var dto = new RegisterUsuarioDto("Usuário", "duplicado@remedio.com", "senha123", 1, null);

        // Act
        var act = () => _sut.RegisterAsync(dto);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("E-mail já cadastrado.");
    }

    // ── DESATIVAR USUÁRIO ─────────────────────────────────────────────────────

    [Fact(DisplayName = "DesativarUsuario_Existente_DesativaEAuditora")]
    public async Task DesativarUsuario_Existente_DesativaEAuditora()
    {
        // Arrange
        var usuario = new UsuarioBuilder().ComIdFixo(5).Build();
        _usuarioRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(usuario);
        _usuarioRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Usuario>())).Returns(Task.CompletedTask);
        _usuarioRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        await _sut.DesativarUsuarioAsync(5, 1);

        // Assert
        usuario.Ativo.Should().BeFalse();
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Usuario", 5, "Desativado",
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "DesativarUsuario_NaoExistente_LancaKeyNotFound")]
    public async Task DesativarUsuario_NaoExistente_LancaKeyNotFound()
    {
        // Arrange
        _usuarioRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Usuario?)null);

        // Act
        var act = () => _sut.DesativarUsuarioAsync(999, 1);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
