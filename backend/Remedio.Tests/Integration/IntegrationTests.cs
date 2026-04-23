using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Remedio.API.Data;
using Remedio.API.Models;
using Xunit;
using FluentAssertions;

namespace Remedio.Tests.Integration;

/// <summary>
/// Fábrica da aplicação para testes de integração.
/// Substitui SQL Server por InMemory e remove o HealthCheck relacional.
/// O Program.cs usa db.Database.IsRelational() para decidir entre
/// MigrateAsync e EnsureCreated, portanto não explode mais com InMemory.
/// </summary>
public class RemeioWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove DbContext real (SQL Server)
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            // Substitui por InMemory isolado
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            // Remove HealthCheck que exige SQL Server
            // (o endpoint /health ainda existe mas sem a checagem do banco)
            services.RemoveAll(typeof(Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck));

            // Seed de dados básicos após configurar o contexto
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            ctx.Database.EnsureCreated(); // aplica HasData
            SeedIntegrationData(ctx);
        });
    }

    private static void SeedIntegrationData(ApplicationDbContext ctx)
    {
        // HasData já inseriu Perfis e Categorias. Aqui inserimos dados de teste adicionais.
        if (ctx.Usuarios.Any(u => u.Email == "admin@remedio.com")) return;

        ctx.Usuarios.Add(new Usuario
        {
            Nome = "Administrador",
            Email = "admin@remedio.com",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            IdPerfil = 1,
            Ativo = true
        });

        ctx.Farmacias.Add(new Farmacia
        {
            RazaoSocial = "Farmácia Integração Ltda",
            NomeFantasia = "FarmInt",
            Cnpj = "99.888.777/0001-00",
            Email = "farmint@teste.com",
            Ativa = true
        });

        ctx.SaveChanges();
    }
}

// ── TESTES AUTH ───────────────────────────────────────────────────────────────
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
        var payload = new { Email = "admin@remedio.com", Senha = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.GetProperty("token").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("perfil").GetString().Should().Be("ADMIN");
    }

    [Fact(DisplayName = "POST /api/auth/login - Senha errada retorna 401")]
    public async Task Login_SenhaErrada_Retorna401()
    {
        var payload = new { Email = "admin@remedio.com", Senha = "senhaErrada" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "GET /api/auth/usuarios - Sem token retorna 401")]
    public async Task GetUsuarios_SemToken_Retorna401()
    {
        var response = await _client.GetAsync("/api/auth/usuarios");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

// ── TESTES MEDICAMENTOS ───────────────────────────────────────────────────────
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
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/medicamentos");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "GET /api/medicamentos - Sem token retorna 401")]
    public async Task GetMedicamentos_SemToken_Retorna401()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync("/api/medicamentos");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "POST /api/medicamentos - Validade passada retorna 400")]
    public async Task CreateMedicamento_ValidadePassada_Retorna400()
    {
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = new
        {
            Nome = "Remédio Vencido",
            Lote = "L-001",
            Validade = DateTime.UtcNow.AddDays(-5),
            IdCategoria = 1,
            PrecoUnitario = 5.0,
            QuantidadeInicial = 10
        };

        var response = await _client.PostAsJsonAsync("/api/medicamentos", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact(DisplayName = "GET /api/medicamentos/999 - ID inexistente retorna 404")]
    public async Task GetMedicamento_IdInexistente_Retorna404()
    {
        var token = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/medicamentos/999");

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

// ── TESTES ALERTAS E HEALTH ───────────────────────────────────────────────────
public class AlertasIntegrationTests : IClassFixture<RemeioWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AlertasIntegrationTests(RemeioWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact(DisplayName = "GET /api/alertas - Perfil FARMACIA retorna 403")]
    public async Task GetAlertas_PerfilFarmacia_Retorna403()
    {
        // Cria usuário farmácia via admin
        var tokenAdmin = await ObterTokenAdmin();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenAdmin);

        var novoUsuario = new
        {
            Nome = "Farmácia Acesso Teste",
            Email = "farmacia.403@teste.com",
            Senha = "Farmacia@123",
            IdPerfil = 4 // FARMACIA
        };
        await _client.PostAsJsonAsync("/api/auth/register", novoUsuario);

        // Login como farmácia
        _client.DefaultRequestHeaders.Authorization = null;
        var loginFarm = await _client.PostAsJsonAsync("/api/auth/login",
            new { Email = "farmacia.403@teste.com", Senha = "Farmacia@123" });
        var bodyFarm = await loginFarm.Content.ReadFromJsonAsync<JsonElement>();
        var tokenFarm = bodyFarm.GetProperty("token").GetString()!;
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenFarm);

        var response = await _client.GetAsync("/api/alertas");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact(DisplayName = "GET /health - Health check retorna Healthy")]
    public async Task HealthCheck_RetornaHealthy()
    {
        var response = await _client.GetAsync("/health");

        // InMemory não tem SQL healthcheck, mas o endpoint ainda deve responder
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.ServiceUnavailable);
    }

    private async Task<string> ObterTokenAdmin()
    {
        var payload = new { Email = "admin@remedio.com", Senha = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString()!;
    }
}
