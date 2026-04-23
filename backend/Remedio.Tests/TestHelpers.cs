using Microsoft.EntityFrameworkCore;
using Remedio.API.Data;
using Remedio.API.Models;

namespace Remedio.Tests;

/// <summary>
/// Fábrica de DbContext in-memory isolado por teste.
/// Como o HasData foi removido do DbContext (seed agora é imperativo no Program.cs),
/// precisamos inserir manualmente os dados básicos aqui.
/// Cada banco tem nome único — completamente isolado entre testes.
/// </summary>
public static class TestDbContextFactory
{
    public static ApplicationDbContext Create(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        SeedBasicos(context);
        return context;
    }

    /// <summary>
    /// Insere Perfis e Categorias básicos necessários para os testes de repositório.
    /// IDs são fixos e consistentes, mas o banco é sempre novo (Guid no nome).
    /// </summary>
    private static void SeedBasicos(ApplicationDbContext ctx)
    {
        if (!ctx.Perfis.Any())
        {
            ctx.Perfis.AddRange(
                new Perfil { IdPerfil = 1, Nome = "ADMIN" },
                new Perfil { IdPerfil = 2, Nome = "GESTOR" },
                new Perfil { IdPerfil = 3, Nome = "OPERADOR" },
                new Perfil { IdPerfil = 4, Nome = "FARMACIA" }
            );
            ctx.SaveChanges();
        }

        if (!ctx.Categorias.Any())
        {
            ctx.Categorias.AddRange(
                new Categoria { IdCategoria = 1, Nome = "Analgésico" },
                new Categoria { IdCategoria = 2, Nome = "Antibiótico" },
                new Categoria { IdCategoria = 3, Nome = "Anti-inflamatório" }
            );
            ctx.SaveChanges();
        }
    }
}

// ─── BUILDERS ────────────────────────────────────────────────────────────────
// Id = 0 → auto-gerado pelo InMemory ao salvar (padrão para testes com banco)
// ComIdFixo(n) → use apenas em mocks Moq onde não há banco real

public class UsuarioBuilder
{
    private int _id = 0;
    private string _nome = "Usuário Teste";
    private string _email = "teste@remedio.com";
    private string _senhaHash = BCrypt.Net.BCrypt.HashPassword("senha123");
    private int _idPerfil = 1;
    private bool _ativo = true;

    public UsuarioBuilder ComIdFixo(int id) { _id = id; return this; }
    public UsuarioBuilder ComNome(string nome) { _nome = nome; return this; }
    public UsuarioBuilder ComEmail(string email) { _email = email; return this; }
    public UsuarioBuilder ComPerfil(int idPerfil) { _idPerfil = idPerfil; return this; }
    public UsuarioBuilder Inativo() { _ativo = false; return this; }

    public Usuario Build() => new()
    {
        IdUsuario = _id,
        Nome = _nome,
        Email = _email,
        SenhaHash = _senhaHash,
        IdPerfil = _idPerfil,
        Ativo = _ativo,
        CriadoEm = DateTime.UtcNow
    };
}

public class MedicamentoBuilder
{
    private int _id = 0;
    private string _nome = "Paracetamol 500mg";
    private string _lote = "LOTE-001";
    private DateTime _validade = DateTime.UtcNow.AddMonths(12);
    private int _idCategoria = 1;
    private decimal _preco = 5.50m;
    private bool _ativo = true;

    public MedicamentoBuilder ComIdFixo(int id) { _id = id; return this; }
    public MedicamentoBuilder ComNome(string nome) { _nome = nome; return this; }
    public MedicamentoBuilder ComLote(string lote) { _lote = lote; return this; }
    public MedicamentoBuilder Vencido() { _validade = DateTime.UtcNow.AddDays(-1); return this; }
    public MedicamentoBuilder VenceEm(DateTime data) { _validade = data; return this; }
    public MedicamentoBuilder ComPreco(decimal preco) { _preco = preco; return this; }
    public MedicamentoBuilder Inativo() { _ativo = false; return this; }

    public Medicamento Build() => new()
    {
        IdMedicamento = _id,
        Nome = _nome,
        Lote = _lote,
        Validade = _validade,
        IdCategoria = _idCategoria,
        PrecoUnitario = _preco,
        Ativo = _ativo,
        Fabricante = "Lab Teste",
        Dosagem = "500mg"
    };
}

public class EstoqueBuilder
{
    private int _id = 0;
    private int _idMedicamento = 0;
    private int _quantidade = 100;
    private int _minimo = 10;

    public EstoqueBuilder ComIdFixo(int id) { _id = id; return this; }
    public EstoqueBuilder ComMedicamento(int id) { _idMedicamento = id; return this; }
    public EstoqueBuilder ComQuantidade(int qtd) { _quantidade = qtd; return this; }
    public EstoqueBuilder ComMinimo(int min) { _minimo = min; return this; }
    public EstoqueBuilder AbaixoDoMinimo() { _quantidade = 5; _minimo = 10; return this; }

    public Estoque Build() => new()
    {
        IdEstoque = _id,
        IdMedicamento = _idMedicamento,
        Quantidade = _quantidade,
        EstoqueMinimo = _minimo,
        DataEntrada = DateTime.UtcNow,
        AtualizadoEm = DateTime.UtcNow
    };
}

public class FarmaciaBuilder
{
    private int _id = 0;
    private string _razao = "Farmácia Saúde Total Ltda";
    private string _fantasia = "Saúde Total";
    private string _cnpj = "12.345.678/0001-90";
    private bool _ativa = true;

    public FarmaciaBuilder ComIdFixo(int id) { _id = id; return this; }
    public FarmaciaBuilder Inativa() { _ativa = false; return this; }
    public FarmaciaBuilder ComCnpj(string cnpj) { _cnpj = cnpj; return this; }

    public Farmacia Build() => new()
    {
        IdFarmacia = _id,
        RazaoSocial = _razao,
        NomeFantasia = _fantasia,
        Cnpj = _cnpj,
        Email = "contato@saudetotal.com",
        Telefone = "(11) 99999-0000",
        Endereco = "Rua das Flores, 123",
        Cidade = "São Paulo",
        Estado = "SP",
        Cep = "01310-100",
        Ativa = _ativa,
        CriadaEm = DateTime.UtcNow
    };
}
