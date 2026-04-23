using FluentAssertions;
using Moq;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services;
using Remedio.API.Services.Interfaces;
using Xunit;

namespace Remedio.Tests.Unit.Services;

public class EstoqueServiceTests
{
    private readonly Mock<IEstoqueRepository> _estoqueRepoMock;
    private readonly Mock<IMedicamentoRepository> _medRepoMock;
    private readonly Mock<IAlertaRepository> _alertaRepoMock;
    private readonly Mock<IAuditoriaService> _auditoriaMock;
    private readonly EstoqueService _sut;

    public EstoqueServiceTests()
    {
        _estoqueRepoMock = new Mock<IEstoqueRepository>();
        _medRepoMock = new Mock<IMedicamentoRepository>();
        _alertaRepoMock = new Mock<IAlertaRepository>();
        _auditoriaMock = new Mock<IAuditoriaService>();

        _sut = new EstoqueService(
            _estoqueRepoMock.Object,
            _medRepoMock.Object,
            _alertaRepoMock.Object,
            _auditoriaMock.Object);
    }

    // ── GET BY MEDICAMENTO ────────────────────────────────────────────────────

    [Fact(DisplayName = "GetByMedicamento_IdValido_RetornaEstoque")]
    public async Task GetByMedicamento_IdValido_RetornaEstoque()
    {
        // Arrange
        var estoque = new EstoqueBuilder().ComMedicamento(1).ComQuantidade(50).Build();
        estoque.Medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();

        _estoqueRepoMock.Setup(r => r.GetByMedicamentoIdAsync(1)).ReturnsAsync(estoque);

        // Act
        var result = await _sut.GetByMedicamentoAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Quantidade.Should().Be(50);
        result.IdMedicamento.Should().Be(1);
    }

    [Fact(DisplayName = "GetByMedicamento_IdInexistente_LancaKeyNotFound")]
    public async Task GetByMedicamento_IdInexistente_LancaKeyNotFound()
    {
        // Arrange
        _estoqueRepoMock.Setup(r => r.GetByMedicamentoIdAsync(999)).ReturnsAsync((Estoque?)null);

        // Act
        var act = () => _sut.GetByMedicamentoAsync(999);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ── AJUSTAR ESTOQUE ───────────────────────────────────────────────────────

    [Fact(DisplayName = "AjustarEstoque_Entrada_AumentaQuantidade")]
    public async Task AjustarEstoque_Entrada_AumentaQuantidade()
    {
        // Arrange
        var estoque = new EstoqueBuilder().ComMedicamento(1).ComQuantidade(50).Build();
        estoque.Medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();

        _estoqueRepoMock.Setup(r => r.GetByMedicamentoIdAsync(1)).ReturnsAsync(estoque);
        _estoqueRepoMock.Setup(r => r.AtualizarQuantidadeAsync(1, 30)).Returns(Task.CompletedTask);
        _estoqueRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _alertaRepoMock.Setup(r => r.GetByMedicamentoAsync(It.IsAny<int>())).ReturnsAsync(new List<Alerta>());
        _alertaRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _estoqueRepoMock.Setup(r => r.GetAbaixoDoMinimoAsync()).ReturnsAsync(new List<Estoque>());

        var dto = new AjusteEstoqueDto(1, 30, TipoMovimentacao.Entrada, "Reposição");

        // Act
        var result = await _sut.AjustarEstoqueAsync(dto, idUsuario: 1);

        // Assert
        _estoqueRepoMock.Verify(r => r.AtualizarQuantidadeAsync(1, 30), Times.Once);
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Estoque", It.IsAny<int>(),
            "Entrada", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "AjustarEstoque_Saida_DebitaQuantidade")]
    public async Task AjustarEstoque_Saida_DebitaQuantidade()
    {
        // Arrange
        var estoque = new EstoqueBuilder().ComMedicamento(1).ComQuantidade(50).Build();
        estoque.Medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();

        _estoqueRepoMock.Setup(r => r.GetByMedicamentoIdAsync(1)).ReturnsAsync(estoque);
        _estoqueRepoMock.Setup(r => r.AtualizarQuantidadeAsync(1, -10)).Returns(Task.CompletedTask);
        _estoqueRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _alertaRepoMock.Setup(r => r.GetByMedicamentoAsync(It.IsAny<int>())).ReturnsAsync(new List<Alerta>());
        _alertaRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _estoqueRepoMock.Setup(r => r.GetAbaixoDoMinimoAsync()).ReturnsAsync(new List<Estoque>());

        var dto = new AjusteEstoqueDto(1, 10, TipoMovimentacao.Saida, "Venda");

        // Act
        await _sut.AjustarEstoqueAsync(dto, idUsuario: 1);

        // Assert
        _estoqueRepoMock.Verify(r => r.AtualizarQuantidadeAsync(1, -10), Times.Once);
    }

    [Fact(DisplayName = "AjustarEstoque_EstoqueInexistente_LancaKeyNotFound")]
    public async Task AjustarEstoque_EstoqueInexistente_LancaKeyNotFound()
    {
        // Arrange
        _estoqueRepoMock.Setup(r => r.GetByMedicamentoIdAsync(999)).ReturnsAsync((Estoque?)null);

        var dto = new AjusteEstoqueDto(999, 10, TipoMovimentacao.Entrada, null);

        // Act
        var act = () => _sut.AjustarEstoqueAsync(dto, 1);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    // ── ABAIXO DO MÍNIMO ──────────────────────────────────────────────────────

    [Fact(DisplayName = "GetAbaixoDoMinimo_ComItens_RetornaLista")]
    public async Task GetAbaixoDoMinimo_ComItens_RetornaLista()
    {
        // Arrange
        var estoque = new EstoqueBuilder().AbaixoDoMinimo().Build();
        estoque.Medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();

        _estoqueRepoMock.Setup(r => r.GetAbaixoDoMinimoAsync()).ReturnsAsync(new List<Estoque> { estoque });

        // Act
        var result = await _sut.GetAbaixoDoMinimoAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().AbaixoDoMinimo.Should().BeTrue();
    }

    // ── VERIFICAR E GERAR ALERTAS ─────────────────────────────────────────────

    [Fact(DisplayName = "VerificarEGerarAlertas_EstoqueAbaixoMinimo_GeraAlerta")]
    public async Task VerificarEGerarAlertas_EstoqueAbaixoMinimo_GeraAlerta()
    {
        // Arrange
        var estoqueAbaixo = new EstoqueBuilder().AbaixoDoMinimo().Build();
        estoqueAbaixo.Medicamento = new MedicamentoBuilder().ComIdFixo(1).ComNome("Paracetamol").Build();

        _estoqueRepoMock.Setup(r => r.GetAbaixoDoMinimoAsync()).ReturnsAsync(new List<Estoque> { estoqueAbaixo });
        _alertaRepoMock.Setup(r => r.GetByMedicamentoAsync(1)).ReturnsAsync(new List<Alerta>());
        _alertaRepoMock.Setup(r => r.AddAsync(It.IsAny<Alerta>())).ReturnsAsync((Alerta a) => a);
        _alertaRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        await _sut.VerificarEGerarAlertasAsync();

        // Assert
        _alertaRepoMock.Verify(r => r.AddAsync(It.Is<Alerta>(a =>
            a.Tipo == TipoAlerta.EstoqueBaixo && a.IdMedicamento == 1)), Times.Once);
    }

    [Fact(DisplayName = "VerificarEGerarAlertas_AlertaJaExiste_NaoDuplicaAlerta")]
    public async Task VerificarEGerarAlertas_AlertaJaExiste_NaoDuplicaAlerta()
    {
        // Arrange
        var estoqueAbaixo = new EstoqueBuilder().AbaixoDoMinimo().Build();
        estoqueAbaixo.Medicamento = new MedicamentoBuilder().ComIdFixo(1).Build();

        var alertaExistente = new Alerta
        {
            IdAlerta = 1, IdMedicamento = 1, Tipo = TipoAlerta.EstoqueBaixo, Ativo = true,
            Mensagem = "Alerta já existente"
        };

        _estoqueRepoMock.Setup(r => r.GetAbaixoDoMinimoAsync()).ReturnsAsync(new List<Estoque> { estoqueAbaixo });
        _alertaRepoMock.Setup(r => r.GetByMedicamentoAsync(1)).ReturnsAsync(new List<Alerta> { alertaExistente });
        _alertaRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(0);

        // Act
        await _sut.VerificarEGerarAlertasAsync();

        // Assert — não deve criar novo alerta
        _alertaRepoMock.Verify(r => r.AddAsync(It.IsAny<Alerta>()), Times.Never);
    }
}
