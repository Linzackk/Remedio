using FluentAssertions;
using Remedio.API.Models;
using Remedio.API.Repositories;
using Remedio.Tests;
using Xunit;

namespace Remedio.Tests.Unit.Repositories;

public class MedicamentoRepositoryTests
{
    [Fact(DisplayName = "GetAllComEstoque_RetornaSomenteMedicamentosAtivos")]
    public async Task GetAllComEstoque_RetornaSomenteMedicamentosAtivos()
    {
        // Arrange — contexto isolado
        await using var ctx = TestDbContextFactory.Create();
        var med1 = new MedicamentoBuilder().ComId(0).ComNome("Ativo").Build();
        var med2 = new MedicamentoBuilder().ComId(0).ComNome("Inativo").Inativo().Build();
        ctx.Medicamentos.AddRange(med1, med2);
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);

        // Act
        var result = await repo.GetAllComEstoqueAsync();

        // Assert
        result.Should().OnlyContain(m => m.Ativo);
        result.Should().HaveCount(1);
        result.First().Nome.Should().Be("Ativo");
    }

    [Fact(DisplayName = "GetVencidosOuProximos_RetornaMedicamentosNoPrazo")]
    public async Task GetVencidosOuProximos_RetornaMedicamentosNoPrazo()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var vencido = new MedicamentoBuilder().ComId(0).ComNome("Vencido").Vencido().Build();
        var proximo = new MedicamentoBuilder().ComId(0).ComNome("Próximo").VenceEm(DateTime.UtcNow.AddDays(20)).Build();
        var ok = new MedicamentoBuilder().ComId(0).ComNome("OK").VenceEm(DateTime.UtcNow.AddYears(1)).Build();

        ctx.Medicamentos.AddRange(vencido, proximo, ok);
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);

        // Act
        var result = await repo.GetVencidosOuProximosAsync(30);

        // Assert
        result.Should().HaveCount(2);
        result.Select(m => m.Nome).Should().Contain(["Vencido", "Próximo"]);
        result.Select(m => m.Nome).Should().NotContain("OK");
    }

    [Fact(DisplayName = "GetByIdComEstoque_IdValido_RetornaMedicamentoComEstoque")]
    public async Task GetByIdComEstoque_IdValido_RetornaMedicamentoComEstoque()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var med = new MedicamentoBuilder().ComId(0).ComNome("Com Estoque").Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync();

        var estoque = new EstoqueBuilder().ComId(0).ComMedicamento(med.IdMedicamento).ComQuantidade(75).Build();
        ctx.Estoques.Add(estoque);
        await ctx.SaveChangesAsync();

        var repo = new MedicamentoRepository(ctx);

        // Act
        var result = await repo.GetByIdComEstoqueAsync(med.IdMedicamento);

        // Assert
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
        // Arrange
        await using var ctx = TestDbContextFactory.Create();

        var med1 = new MedicamentoBuilder().ComId(0).ComNome("Baixo").Build();
        var med2 = new MedicamentoBuilder().ComId(0).ComNome("Normal").Build();
        ctx.Medicamentos.AddRange(med1, med2);
        await ctx.SaveChangesAsync();

        ctx.Estoques.AddRange(
            new EstoqueBuilder().ComId(0).ComMedicamento(med1.IdMedicamento).AbaixoDoMinimo().Build(),
            new EstoqueBuilder().ComId(0).ComMedicamento(med2.IdMedicamento).ComQuantidade(100).ComMinimo(10).Build()
        );
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);

        // Act
        var result = await repo.GetAbaixoDoMinimoAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Medicamento!.Nome.Should().Be("Baixo");
    }

    [Fact(DisplayName = "AtualizarQuantidade_Entrada_IncrementaCorretamente")]
    public async Task AtualizarQuantidade_Entrada_IncrementaCorretamente()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();

        var med = new MedicamentoBuilder().ComId(0).Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync();

        var estoque = new EstoqueBuilder().ComId(0).ComMedicamento(med.IdMedicamento).ComQuantidade(50).Build();
        ctx.Estoques.Add(estoque);
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);

        // Act
        await repo.AtualizarQuantidadeAsync(med.IdMedicamento, 30);
        await ctx.SaveChangesAsync();

        // Assert
        var atualizado = await repo.GetByMedicamentoIdAsync(med.IdMedicamento);
        atualizado!.Quantidade.Should().Be(80);
    }

    [Fact(DisplayName = "AtualizarQuantidade_ResultadoNegativo_LancaInvalidOperation")]
    public async Task AtualizarQuantidade_ResultadoNegativo_LancaInvalidOperation()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();

        var med = new MedicamentoBuilder().ComId(0).Build();
        ctx.Medicamentos.Add(med);
        await ctx.SaveChangesAsync();

        var estoque = new EstoqueBuilder().ComId(0).ComMedicamento(med.IdMedicamento).ComQuantidade(5).Build();
        ctx.Estoques.Add(estoque);
        await ctx.SaveChangesAsync();

        var repo = new EstoqueRepository(ctx);

        // Act — tenta debitar mais do que há
        var act = () => repo.AtualizarQuantidadeAsync(med.IdMedicamento, -100);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*negativo*");
    }
}

public class FarmaciaRepositoryTests
{
    [Fact(DisplayName = "GetByCnpj_CnpjExistente_RetornaFarmacia")]
    public async Task GetByCnpj_CnpjExistente_RetornaFarmacia()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var farmacia = new FarmaciaBuilder().ComCnpj("12.345.678/0001-90").Build();
        ctx.Farmacias.Add(farmacia);
        await ctx.SaveChangesAsync();

        var repo = new FarmaciaRepository(ctx);

        // Act
        var result = await repo.GetByCnpjAsync("12.345.678/0001-90");

        // Assert
        result.Should().NotBeNull();
        result!.Cnpj.Should().Be("12.345.678/0001-90");
    }

    [Fact(DisplayName = "GetByCnpj_CnpjInexistente_RetornaNull")]
    public async Task GetByCnpj_CnpjInexistente_RetornaNull()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var repo = new FarmaciaRepository(ctx);

        // Act
        var result = await repo.GetByCnpjAsync("00.000.000/0000-00");

        // Assert
        result.Should().BeNull();
    }
}

public class UsuarioRepositoryTests
{
    [Fact(DisplayName = "GetByEmail_EmailExistente_RetornaUsuarioComPerfil")]
    public async Task GetByEmail_EmailExistente_RetornaUsuarioComPerfil()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var usuario = new UsuarioBuilder().ComEmail("admin@remedio.com").ComPerfil(1).Build();
        ctx.Usuarios.Add(usuario);
        await ctx.SaveChangesAsync();

        var repo = new UsuarioRepository(ctx);

        // Act
        var result = await repo.GetByEmailAsync("admin@remedio.com");

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be("admin@remedio.com");
        result.Perfil.Should().NotBeNull();
        result.Perfil!.Nome.Should().Be("ADMIN");
    }

    [Fact(DisplayName = "EmailExiste_EmailCadastrado_RetornaTrue")]
    public async Task EmailExiste_EmailCadastrado_RetornaTrue()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var usuario = new UsuarioBuilder().ComEmail("existente@remedio.com").Build();
        ctx.Usuarios.Add(usuario);
        await ctx.SaveChangesAsync();

        var repo = new UsuarioRepository(ctx);

        // Act
        var existe = await repo.EmailExisteAsync("existente@remedio.com");

        // Assert
        existe.Should().BeTrue();
    }

    [Fact(DisplayName = "EmailExiste_EmailNaoCadastrado_RetornaFalse")]
    public async Task EmailExiste_EmailNaoCadastrado_RetornaFalse()
    {
        // Arrange
        await using var ctx = TestDbContextFactory.Create();
        var repo = new UsuarioRepository(ctx);

        // Act
        var existe = await repo.EmailExisteAsync("naoexiste@remedio.com");

        // Assert
        existe.Should().BeFalse();
    }
}
