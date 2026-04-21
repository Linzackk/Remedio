using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Remedio.API.Data;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Xunit;
using FluentAssertions;

namespace Remedio.Tests.Integration;

/// <summary>
/// Fábrica da aplicação para testes de integração com banco InMemory isolado.
/// </summary>
public class RemeioWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove o DbContext real
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            // Substitui por InMemory isolado
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            // Seed de dados básicos
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            ctx.Database.EnsureCreated();
            SeedIntegrationData(ctx);
        });
    }

    private static void SeedIntegrationData(ApplicationDbContext ctx)
    {
        if (ctx.Perfis.Any()) return;

        ctx.Perfis.AddRange(
            new Perfil { IdPerfil = 1, Nome = "ADMIN" },
            new Perfil { IdPerfil = 2, Nome = "GESTOR" },
            new Perfil { IdPerfil = 3, Nome = "OPERADOR" },
            new Perfil { IdPerfil = 4, Nome = "FARMACIA" }
        );

        ctx.Categorias.Add(new Categoria { IdCategoria = 1, Nome = "Analgésico" });

        var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
        ctx.Usuarios.Add(new Usuario
        {
            IdUsuario = 1, Nome = "Administrador", Email = "admin@remedio.com",
            SenhaHash = adminHash, IdPerfil = 1, Ativo = true
        });

        ctx.Farmacias.Add(new Farmacia
        {
            IdFarmacia = 1, RazaoSocial = "Farmácia Integração Ltda",
            NomeFantasia = "FarmInt", Cnpj = "99.888.777/0001-00",
            Email = "farmint@teste.com", Ativa = true
        });

        ctx.SaveChanges();
    }
}

// ── TESTES DE INTEGRAÇÃO ──────────────────────────────────────────────────────
public class AuthIntegrationTests : IClassFixture<RemeioWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(RemeioWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact(DisplayName = "POST /api/auth/login - Credenciais válidas retorna 200 com token")]
    public async Task Login_CredenciaisValidas_Retorna200ComToken()
    {
        // Arrange
        var payload = new { Email = "admin@remedio.com", Senha = "Admin@123" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.GetProperty("token").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("perfil").GetString().Should().Be("ADMIN");
    }

    [Fact(DisplayName = "POST /api/auth/login - Senha errada retorna 401")]
    public async Task Login_SenhaErrada_Retorna401()
    {
        // Arrange
        var payload = new { Email = "admin@remedio.com", Senha = "senhaErrada" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "GET /api/auth/usuarios - Sem token retorna 401")]
    public async Task GetUsuarios_SemToken_Retorna401()
    {
        // Act
        var response = await _client.GetAsync("/api/auth/usuarios");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

public class MedicamentosIntegrationTests : IClassFixture<RemeioWebApplicationFactory>
{
    private readonly HttpClient _client;

    public MedicamentosIntegrationTests(RemeioWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact(DisplayName = "GET /api/medicamentos - Com token retorna 200")]
    public async Task GetMedicamentos_ComToken_Retorna200()
    {
        // Arrange
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/medicamentos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "GET /api/medicamentos - Sem token retorna 401")]
    public async Task GetMedicamentos_SemToken_Retorna401()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        // Act
        var response = await _client.GetAsync("/api/medicamentos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "POST /api/medicamentos - Validade passada retorna 400")]
    public async Task CreateMedicamento_ValidadePassada_Retorna400()
    {
        // Arrange
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = new
        {
            Nome = "Remédio Vencido", Lote = "L-001",
            Validade = DateTime.UtcNow.AddDays(-5),
            IdCategoria = 1, PrecoUnitario = 5.0, QuantidadeInicial = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/medicamentos", payload);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact(DisplayName = "GET /api/medicamentos/999 - ID inexistente retorna 404")]
    public async Task GetMedicamento_IdInexistente_Retorna404()
    {
        // Arrange
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/medicamentos/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<string> ObterTokenAdmin()
    {
        var payload = new { Email = "admin@remedio.com", Senha = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString()!;
    }
}

public class AlertasIntegrationTests : IClassFixture<RemeioWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AlertasIntegrationTests(RemeioWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact(DisplayName = "GET /api/alertas - Com perfil FARMACIA retorna 403")]
    public async Task GetAlertas_PerfilFarmacia_Retorna403()
    {
        // Arrange - registra usuário farmácia e faz login
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Cria usuário farmácia
        var novoUsuario = new
        {
            Nome = "Farmácia User", Email = "farmacia.acesso@teste.com",
            Senha = "Farmacia@123", IdPerfil = 4
        };
        await _client.PostAsJsonAsync("/api/auth/register", novoUsuario);

        // Login como farmácia
        _client.DefaultRequestHeaders.Authorization = null;
        var loginFarm = await _client.PostAsJsonAsync("/api/auth/login",
            new { Email = "farmacia.acesso@teste.com", Senha = "Farmacia@123" });
        var bodyFarm = await loginFarm.Content.ReadFromJsonAsync<JsonElement>();
        var tokenFarm = bodyFarm.GetProperty("token").GetString()!;
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenFarm);

        // Act
        var response = await _client.GetAsync("/api/alertas");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact(DisplayName = "GET /health - Health check retorna 200")]
    public async Task HealthCheck_Retorna200()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task<string> ObterTokenAdmin()
    {
        var payload = new { Email = "admin@remedio.com", Senha = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString()!;
    }
}
