using FluentAssertions;
using Moq;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services;
using Xunit;

namespace Remedio.Tests.Unit.Services;

// ── NF-e ──────────────────────────────────────────────────────────────────────
public class NfeServiceTests
{
    private readonly NfeService _sut = new();

    [Fact(DisplayName = "Emitir_PedidoValido_RetornaNotaFiscalMock")]
    public async Task Emitir_PedidoValido_RetornaNotaFiscalMock()
    {
        // Arrange
        var pedido = CriarPedidoCompleto();

        // Act
        var nota = await _sut.EmitirAsync(pedido);

        // Assert
        nota.Should().NotBeNull();
        nota.Numero.Should().StartWith("NFE-");
        nota.ChaveAcesso.Should().NotBeNullOrEmpty();
        nota.XmlConteudo.Should().Contain("<nfeProc");
        nota.Status.Should().Be(StatusNfe.Autorizada);
        nota.ValorTotal.Should().Be(pedido.ValorTotal - pedido.DescontoAplicado);
    }

    [Fact(DisplayName = "Emitir_GeraNumeroUnicoParaCadaPedido")]
    public async Task Emitir_GeraNumeroUnicoParaCadaPedido()
    {
        // Arrange
        var pedido1 = CriarPedidoCompleto();
        pedido1.IdPedido = 1;
        var pedido2 = CriarPedidoCompleto();
        pedido2.IdPedido = 2;

        // Act
        var nota1 = await _sut.EmitirAsync(pedido1);
        var nota2 = await _sut.EmitirAsync(pedido2);

        // Assert
        nota1.Numero.Should().NotBe(nota2.Numero);
        nota1.ChaveAcesso.Should().NotBe(nota2.ChaveAcesso);
    }

    [Fact(DisplayName = "Emitir_XmlContemDadosFarmacia")]
    public async Task Emitir_XmlContemDadosFarmacia()
    {
        // Arrange
        var pedido = CriarPedidoCompleto();
        pedido.Farmacia = new Farmacia
        {
            Cnpj = "12.345.678/0001-90",
            RazaoSocial = "Farmácia Teste Ltda"
        };

        // Act
        var nota = await _sut.EmitirAsync(pedido);

        // Assert
        nota.XmlConteudo.Should().Contain("Farmácia Teste Ltda");
    }

    [Fact(DisplayName = "Emitir_ValorFinalDescontado")]
    public async Task Emitir_ValorFinalDescontado()
    {
        // Arrange
        var pedido = CriarPedidoCompleto();
        pedido.ValorTotal = 1000m;
        pedido.DescontoAplicado = 100m;

        // Act
        var nota = await _sut.EmitirAsync(pedido);

        // Assert
        nota.ValorTotal.Should().Be(900m);
    }

    private static Pedido CriarPedidoCompleto() => new()
    {
        IdPedido = 1,
        IdFarmacia = 1,
        ValorTotal = 500m,
        DescontoAplicado = 0m,
        Farmacia = new Farmacia
        {
            Cnpj = "00.000.000/0001-00",
            RazaoSocial = "Farmácia Padrão"
        },
        Itens =
        [
            new ItemPedido
            {
                IdMedicamento = 1,
                Quantidade = 10,
                PrecoUnitario = 50m,
                Medicamento = new Medicamento { Nome = "Paracetamol", Lote = "LOTE-001" }
            }
        ]
    };
}

// ── AUDITORIA ─────────────────────────────────────────────────────────────────
public class AuditoriaServiceTests
{
    private readonly Mock<IAuditoriaRepository> _repoMock;
    private readonly AuditoriaService _sut;

    public AuditoriaServiceTests()
    {
        _repoMock = new Mock<IAuditoriaRepository>();
        _sut = new AuditoriaService(_repoMock.Object);
    }

    [Fact(DisplayName = "Registrar_DadosValidos_ChamaRepositorio")]
    public async Task Registrar_DadosValidos_ChamaRepositorio()
    {
        // Arrange
        _repoMock.Setup(r => r.RegistrarAsync(It.IsAny<AuditoriaLog>())).Returns(Task.CompletedTask);

        // Act
        await _sut.RegistrarAsync(1, "Pedido", 10, "Criado", null, "Pedido #10", "192.168.0.1");

        // Assert
        _repoMock.Verify(r => r.RegistrarAsync(It.Is<AuditoriaLog>(l =>
            l.IdUsuario == 1 &&
            l.Entidade == "Pedido" &&
            l.EntidadeId == 10 &&
            l.Acao == "Criado"
        )), Times.Once);
    }

    [Fact(DisplayName = "GetByEntidade_RetornaLogs")]
    public async Task GetByEntidade_RetornaLogs()
    {
        // Arrange
        var logs = new List<AuditoriaLog>
        {
            new() { IdAuditoria = 1, Entidade = "Pedido", EntidadeId = 1,
                    Acao = "Criado", OcorridoEm = DateTime.UtcNow,
                    Usuario = new Usuario { Nome = "Admin" } }
        };
        _repoMock.Setup(r => r.GetByEntidadeAsync("Pedido", 1)).ReturnsAsync(logs);

        // Act
        var result = await _sut.GetByEntidadeAsync("Pedido", 1);

        // Assert
        result.Should().HaveCount(1);
        result.First().Acao.Should().Be("Criado");
        result.First().NomeUsuario.Should().Be("Admin");
    }

    [Fact(DisplayName = "Registrar_SemValorAnterior_RegistraComNull")]
    public async Task Registrar_SemValorAnterior_RegistraComNull()
    {
        // Arrange
        _repoMock.Setup(r => r.RegistrarAsync(It.IsAny<AuditoriaLog>())).Returns(Task.CompletedTask);

        // Act
        await _sut.RegistrarAsync(1, "Medicamento", 5, "Criado", null, "Paracetamol", "127.0.0.1");

        // Assert
        _repoMock.Verify(r => r.RegistrarAsync(It.Is<AuditoriaLog>(l =>
            l.ValorAnterior == null && l.ValorNovo == "Paracetamol"
        )), Times.Once);
    }
}
