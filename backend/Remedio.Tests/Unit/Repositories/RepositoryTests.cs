using FluentAssertions;
using Remedio.API.Models;
using Remedio.API.Repositories;
using Remedio.Tests;
using Xunit;

namespace Remedio.Tests.Unit.Repositories;

// ─────────────────────────────────────────────────────────────────────────────
// NOTA: todos os contextos usam TestDbContextFactory.Create() que chama
// EnsureCreated(). Isso já aplica o HasData (Perfis 1-4, Categorias 1-5).
// Por isso NUNCA inserimos Perfis ou Categorias manualmente nos testes.
// Todos os builders usam Id = 0 para que o InMemory gere o ID automaticamente.
// ─────────────────────────────────────────────────────────────────────────────

public class MedicamentoRepositoryTests
{
    [Fact(DisplayName = "GetAllComEstoque_RetornaSomenteMedicamentosAtivos")]
    public async Task GetAllComEstoque_RetornaSomenteMedicamentosAtivos()
    {
        await using var ctx = TestDbContextFactory.Create();

        // IdCategoria = 1 já existe via HasData — não precisa criar
        ctx.Medicamentos.AddRange(
            new MedicamentoBuilder().ComNome("Ativo").Build(),
            new MedicamentoBuilder().ComNome("Inativo").Inativo().Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);
        var result = await repo.GetAllComEstoqueAsync();

        result.Should().OnlyContain(m => m.Ativo);
        result.Should().HaveCount(1);
        result.First().Nome.Should().Be("Ativo");
    }

    [Fact(DisplayName = "GetVencidosOuProximos_RetornaMedicamentosNoPrazo")]
    public async Task GetVencidosOuProximos_RetornaMedicamentosNoPrazo()
    {
        await using var ctx = TestDbContextFactory.Create();

        ctx.Medicamentos.AddRange(
            new MedicamentoBuilder().ComNome("Vencido").Vencido().Build(),
            new MedicamentoBuilder().ComNome("Próximo").VenceEm(DateTime.UtcNow.AddDays(20)).Build(),
            new MedicamentoBuilder().ComNome("OK").VenceEm(DateTime.UtcNow.AddYears(1)).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);
        var result = await repo.GetVencidosOuProximosAsync(30);

        result.Should().HaveCount(2);
        result.Select(m => m.Nome).Should().Contain(new[] { "Vencido", "Próximo" });
        result.Select(m => m.Nome).Should().NotContain("OK");
    }

    [Fact(DisplayName = "GetByIdComEstoque_IdValido_RetornaMedicamentoComEstoque")]
    public async Task GetByIdComEstoque_IdValido_RetornaMedicamentoComEstoque()
    {
        await using var ctx = TestDbContextFactory.Create();

        var med = new MedicamentoBuilder().ComNome("Com Estoque").Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync(); // gera med.IdMedicamento

        ctx.Estoques.Add(
            new EstoqueBuilder().ComMedicamento(med.IdMedicamento).ComQuantidade(75).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);
        var result = await repo.GetByIdComEstoqueAsync(med.IdMedicamento);

        result.Should().NotBeNull();
        result!.Estoque.Should().NotBeNull();
        result.Estoque!.Quantidade.Should().Be(75);
    }
}

public class EstoqueRepositoryTests
{
    [Fact(DisplayName = "GetAbaixoDoMinimo_RetornaEstoquesAbaixoDoLimite")]
    public async Task GetAbaixoDoMinimo_RetornaEstoquesAbaixoDoLimite()
    {
        await using var ctx = TestDbContextFactory.Create();

        var med1 = new MedicamentoBuilder().ComNome("Baixo").Build();
        var med2 = new MedicamentoBuilder().ComNome("Normal").Build();
        ctx.Medicamentos.AddRange(med1, med2);
        await ctx.SaveChangesAsync();

        ctx.Estoques.AddRange(
            new EstoqueBuilder().ComMedicamento(med1.IdMedicamento).AbaixoDoMinimo().Build(),
            new EstoqueBuilder().ComMedicamento(med2.IdMedicamento).ComQuantidade(100).ComMinimo(10).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);
        var result = await repo.GetAbaixoDoMinimoAsync();

        result.Should().HaveCount(1);
        result.First().Medicamento!.Nome.Should().Be("Baixo");
    }

    [Fact(DisplayName = "AtualizarQuantidade_Entrada_IncrementaCorretamente")]
    public async Task AtualizarQuantidade_Entrada_IncrementaCorretamente()
    {
        await using var ctx = TestDbContextFactory.Create();

        var med = new MedicamentoBuilder().Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync();

        ctx.Estoques.Add(
            new EstoqueBuilder().ComMedicamento(med.IdMedicamento).ComQuantidade(50).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);
        await repo.AtualizarQuantidadeAsync(med.IdMedicamento, 30);
        await ctx.SaveChangesAsync();

        var atualizado = await repo.GetByMedicamentoIdAsync(med.IdMedicamento);
        atualizado!.Quantidade.Should().Be(80);
    }

    [Fact(DisplayName = "AtualizarQuantidade_ResultadoNegativo_LancaInvalidOperation")]
    public async Task AtualizarQuantidade_ResultadoNegativo_LancaInvalidOperation()
    {
        await using var ctx = TestDbContextFactory.Create();

        var med = new MedicamentoBuilder().Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync();

        ctx.Estoques.Add(
            new EstoqueBuilder().ComMedicamento(med.IdMedicamento).ComQuantidade(5).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);
        var act = () => repo.AtualizarQuantidadeAsync(med.IdMedicamento, -100);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*negativo*");
    }
}

public class FarmaciaRepositoryTests
{
    [Fact(DisplayName = "GetByCnpj_CnpjExistente_RetornaFarmacia")]
    public async Task GetByCnpj_CnpjExistente_RetornaFarmacia()
    {
        await using var ctx = TestDbContextFactory.Create();

        ctx.Farmacias.Add(new FarmaciaBuilder().ComCnpj("12.345.678/0001-90").Build());
        await ctx.SaveChangesAsync();

        var repo = new FarmaciaRepository(ctx);
        var result = await repo.GetByCnpjAsync("12.345.678/0001-90");

        result.Should().NotBeNull();
        result!.Cnpj.Should().Be("12.345.678/0001-90");
    }

    [Fact(DisplayName = "GetByCnpj_CnpjInexistente_RetornaNull")]
    public async Task GetByCnpj_CnpjInexistente_RetornaNull()
    {
        await using var ctx = TestDbContextFactory.Create();

        var repo = new FarmaciaRepository(ctx);
        var result = await repo.GetByCnpjAsync("00.000.000/0000-00");

        result.Should().BeNull();
    }
}

public class UsuarioRepositoryTests
{
    [Fact(DisplayName = "GetByEmail_EmailExistente_RetornaUsuarioComPerfil")]
    public async Task GetByEmail_EmailExistente_RetornaUsuarioComPerfil()
    {
        await using var ctx = TestDbContextFactory.Create();

        // IdPerfil = 1 (ADMIN) já existe via HasData — não criamos o Perfil aqui
        ctx.Usuarios.Add(
            new UsuarioBuilder().ComEmail("repo.admin@remedio.com").ComPerfil(1).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new UsuarioRepository(ctx);
        var result = await repo.GetByEmailAsync("repo.admin@remedio.com");

        result.Should().NotBeNull();
        result!.Email.Should().Be("repo.admin@remedio.com");
        result.Perfil.Should().NotBeNull();
        result.Perfil!.Nome.Should().Be("ADMIN");
    }

    [Fact(DisplayName = "EmailExiste_EmailCadastrado_RetornaTrue")]
    public async Task EmailExiste_EmailCadastrado_RetornaTrue()
    {
        await using var ctx = TestDbContextFactory.Create();

        ctx.Usuarios.Add(
            new UsuarioBuilder().ComEmail("existente@remedio.com").Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new UsuarioRepository(ctx);
        var existe = await repo.EmailExisteAsync("existente@remedio.com");

        existe.Should().BeTrue();
    }

    [Fact(DisplayName = "EmailExiste_EmailNaoCadastrado_RetornaFalse")]
    public async Task EmailExiste_EmailNaoCadastrado_RetornaFalse()
    {
        await using var ctx = TestDbContextFactory.Create();

        var repo = new UsuarioRepository(ctx);
        var existe = await repo.EmailExisteAsync("naoexiste@remedio.com");

        existe.Should().BeFalse();
    }
}
