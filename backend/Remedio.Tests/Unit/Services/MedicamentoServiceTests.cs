using FluentAssertions;
using Moq;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services;
using Remedio.API.Services.Interfaces;
using Xunit;

namespace Remedio.Tests.Unit.Services;

public class MedicamentoServiceTests
{
    private readonly Mock<IMedicamentoRepository> _medRepoMock;
    private readonly Mock<IEstoqueRepository> _estoqueRepoMock;
    private readonly Mock<IAuditoriaService> _auditoriaMock;
    private readonly MedicamentoService _sut;

    public MedicamentoServiceTests()
    {
        _medRepoMock = new Mock<IMedicamentoRepository>();
        _estoqueRepoMock = new Mock<IEstoqueRepository>();
        _auditoriaMock = new Mock<IAuditoriaService>();
        _sut = new MedicamentoService(_medRepoMock.Object, _estoqueRepoMock.Object, _auditoriaMock.Object);
    }

    // ── GET ALL ───────────────────────────────────────────────────────────────

    [Fact(DisplayName = "GetAll_RetornaListaMedicamentos")]
    public async Task GetAll_RetornaListaMedicamentos()
    {
        // Arrange
        var medicamentos = new List<Medicamento>
        {
            CriarMedicamentoCompleto(1, "Paracetamol"),
            CriarMedicamentoCompleto(2, "Ibuprofeno")
        };
        _medRepoMock.Setup(r => r.GetAllComEstoqueAsync()).ReturnsAsync(medicamentos);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Select(m => m.Nome).Should().Contain(["Paracetamol", "Ibuprofeno"]);
    }

    [Fact(DisplayName = "GetAll_SemMedicamentos_RetornaListaVazia")]
    public async Task GetAll_SemMedicamentos_RetornaListaVazia()
    {
        // Arrange
        _medRepoMock.Setup(r => r.GetAllComEstoqueAsync()).ReturnsAsync(new List<Medicamento>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    // ── GET BY ID ─────────────────────────────────────────────────────────────

    [Fact(DisplayName = "GetById_IdValido_RetornaMedicamento")]
    public async Task GetById_IdValido_RetornaMedicamento()
    {
        // Arrange
        var medicamento = CriarMedicamentoCompleto(1, "Dipirona");
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(1)).ReturnsAsync(medicamento);

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.IdMedicamento.Should().Be(1);
        result.Nome.Should().Be("Dipirona");
    }

    [Fact(DisplayName = "GetById_IdInexistente_LancaKeyNotFound")]
    public async Task GetById_IdInexistente_LancaKeyNotFound()
    {
        // Arrange
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(999)).ReturnsAsync((Medicamento?)null);

        // Act
        var act = () => _sut.GetByIdAsync(999);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*999*");
    }

    // ── CREATE ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Create_DadosValidos_CriaMedicamentoEEstoque")]
    public async Task Create_DadosValidos_CriaMedicamentoEEstoque()
    {
        // Arrange
        var dto = new CreateMedicamentoDto(
            "Amoxicilina", "Antibiótico", "500mg", "FabLab",
            "LOTE-A1", DateTime.UtcNow.AddYears(2), 1, 12.50m, 200, 20);

        var medicamentoCriado = new MedicamentoBuilder().ComIdFixo(10).ComNome("Amoxicilina").Build();
        medicamentoCriado.Categoria = new Categoria { IdCategoria = 1, Nome = "Antibiótico" };
        medicamentoCriado.Estoque = new EstoqueBuilder().ComMedicamento(10).ComQuantidade(200).Build();

        _medRepoMock.Setup(r => r.AddAsync(It.IsAny<Medicamento>()))
            .Callback<Medicamento>(m => m.IdMedicamento = 10)
            .ReturnsAsync((Medicamento m) => m);
        _medRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(10)).ReturnsAsync(medicamentoCriado);
        _estoqueRepoMock.Setup(r => r.AddAsync(It.IsAny<Estoque>())).ReturnsAsync((Estoque e) => e);
        _estoqueRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _sut.CreateAsync(dto, idUsuario: 1);

        // Assert
        result.Should().NotBeNull();
        result.Nome.Should().Be("Amoxicilina");
        _estoqueRepoMock.Verify(r => r.AddAsync(It.IsAny<Estoque>()), Times.Once);
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Medicamento", It.IsAny<int>(),
            "Criado", null, It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "Create_ValidadePassada_LancaInvalidOperation")]
    public async Task Create_ValidadePassada_LancaInvalidOperation()
    {
        // Arrange
        var dto = new CreateMedicamentoDto(
            "Remédio Vencido", null, null, null,
            "LOTE-X", DateTime.UtcNow.AddDays(-1), 1, 5m, 10, 0);

        // Act
        var act = () => _sut.CreateAsync(dto, idUsuario: 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*validade*");
    }

    // ── UPDATE ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Update_CamposValidos_AtualizaEAuditora")]
    public async Task Update_CamposValidos_AtualizaEAuditora()
    {
        // Arrange
        var medicamento = new MedicamentoBuilder().ComIdFixo(1).ComNome("Nome Antigo").Build();
        var atualizado = CriarMedicamentoCompleto(1, "Nome Novo");

        _medRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(medicamento);
        _medRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Medicamento>())).Returns(Task.CompletedTask);
        _medRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(1)).ReturnsAsync(atualizado);

        var dto = new UpdateMedicamentoDto("Nome Novo", null, null, null, null, null, null, null);

        // Act
        var result = await _sut.UpdateAsync(1, dto, idUsuario: 1);

        // Assert
        result.Nome.Should().Be("Nome Novo");
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Medicamento", 1,
            "Atualizado", "Nome Antigo", "Nome Novo", It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "Update_MedicamentoInexistente_LancaKeyNotFound")]
    public async Task Update_MedicamentoInexistente_LancaKeyNotFound()
    {
        // Arrange
        _medRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Medicamento?)null);

        var dto = new UpdateMedicamentoDto("Teste", null, null, null, null, null, null, null);

        // Act
        var act = () => _sut.UpdateAsync(999, dto, 1);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ── DELETE ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Delete_Existente_DesativaEAuditora")]
    public async Task Delete_Existente_DesativaEAuditora()
    {
        // Arrange
        var medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();
        _medRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(medicamento);
        _medRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Medicamento>())).Returns(Task.CompletedTask);
        _medRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        await _sut.DeleteAsync(1, idUsuario: 1);

        // Assert
        medicamento.Ativo.Should().BeFalse();
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Medicamento", 1,
            "Desativado", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    // ── ALERTAS VENCIMENTO ────────────────────────────────────────────────────

    [Fact(DisplayName = "GetAlertasVencimento_ComMedicamentosProximos_RetornaAlertas")]
    public async Task GetAlertasVencimento_ComMedicamentosProximos_RetornaAlertas()
    {
        // Arrange
        var medicamentos = new List<Medicamento>
        {
            new MedicamentoBuilder().ComIdFixo(1).ComNome("Quase Vencido").VenceEm(DateTime.UtcNow.AddDays(10)).Build(),
            new MedicamentoBuilder().ComIdFixo(2).ComNome("Já Vencido").Vencido().Build()
        };
        _medRepoMock.Setup(r => r.GetVencidosOuProximosAsync(30)).ReturnsAsync(medicamentos);

        // Act
        var result = await _sut.GetAlertasVencimentoAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(a => a.Tipo == "ValidadeProxima");
        result.Should().Contain(a => a.Tipo == "Vencido");
    }

    // ── HELPERS ───────────────────────────────────────────────────────────────

    private static Medicamento CriarMedicamentoCompleto(int id, string nome)
    {
        var med = new MedicamentoBuilder().ComIdFixo(id).ComNome(nome).Build();
        med.Categoria = new Categoria { IdCategoria = 1, Nome = "Analgésico" };
        med.Estoque = new EstoqueBuilder().ComMedicamento(id).ComQuantidade(100).Build();
        return med;
    }
}
