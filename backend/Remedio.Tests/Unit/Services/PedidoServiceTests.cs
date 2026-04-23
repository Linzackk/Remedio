using FluentAssertions;
using Moq;
using Remedio.API.DTOs;
using Remedio.API.Models;
using Remedio.API.Repositories.Interfaces;
using Remedio.API.Services;
using Remedio.API.Services.Interfaces;
using Xunit;

namespace Remedio.Tests.Unit.Services;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidoRepoMock;
    private readonly Mock<IEstoqueRepository> _estoqueRepoMock;
    private readonly Mock<IMedicamentoRepository> _medRepoMock;
    private readonly Mock<IFarmaciaRepository> _farmaciaRepoMock;
    private readonly Mock<INfeService> _nfeMock;
    private readonly Mock<IAuditoriaService> _auditoriaMock;
    private readonly Mock<IEstoqueService> _estoqueServiceMock;
    private readonly PedidoService _sut;

    public PedidoServiceTests()
    {
        _pedidoRepoMock = new Mock<IPedidoRepository>();
        _estoqueRepoMock = new Mock<IEstoqueRepository>();
        _medRepoMock = new Mock<IMedicamentoRepository>();
        _farmaciaRepoMock = new Mock<IFarmaciaRepository>();
        _nfeMock = new Mock<INfeService>();
        _auditoriaMock = new Mock<IAuditoriaService>();
        _estoqueServiceMock = new Mock<IEstoqueService>();

        _sut = new PedidoService(
            _pedidoRepoMock.Object,
            _estoqueRepoMock.Object,
            _medRepoMock.Object,
            _farmaciaRepoMock.Object,
            _nfeMock.Object,
            _auditoriaMock.Object,
            _estoqueServiceMock.Object);
    }

    // ── CREATE ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Create_PedidoValido_CriaPedidoDebitaEstoque")]
    public async Task Create_PedidoValido_CriaPedidoDebitaEstoque()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().ComIdFixo(1).Build();
        var medicamento = CriarMedicamentoComEstoque(1, 100);
        var pedidoCriado = CriarPedidoCompleto(1, farmacia);

        _farmaciaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(farmacia);
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(1)).ReturnsAsync(medicamento);
        _pedidoRepoMock.Setup(r => r.AddAsync(It.IsAny<Pedido>()))
            .Callback<Pedido>(p => p.IdPedido = 1).ReturnsAsync((Pedido p) => p);
        _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _estoqueRepoMock.Setup(r => r.AtualizarQuantidadeAsync(1, -10)).Returns(Task.CompletedTask);
        _estoqueRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _estoqueServiceMock.Setup(s => s.VerificarEGerarAlertasAsync()).Returns(Task.CompletedTask);
        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedidoCriado);

        var dto = new CreatePedidoDto(1, [new ItemPedidoDto(1, 10)], null);

        // Act
        var result = await _sut.CreateAsync(dto, idUsuario: 2);

        // Assert
        result.Should().NotBeNull();
        result.IdPedido.Should().Be(1);
        _estoqueRepoMock.Verify(r => r.AtualizarQuantidadeAsync(1, -10), Times.Once);
        _auditoriaMock.Verify(a => a.RegistrarAsync(2, "Pedido", 1,
            "Criado", null, It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "Create_FarmaciaNaoEncontrada_LancaKeyNotFound")]
    public async Task Create_FarmaciaNaoEncontrada_LancaKeyNotFound()
    {
        // Arrange
        _farmaciaRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Farmacia?)null);

        var dto = new CreatePedidoDto(999, [new ItemPedidoDto(1, 5)], null);

        // Act
        var act = () => _sut.CreateAsync(dto, 1);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*Farmácia*");
    }

    [Fact(DisplayName = "Create_FarmaciaInativa_LancaInvalidOperation")]
    public async Task Create_FarmaciaInativa_LancaInvalidOperation()
    {
        // Arrange
        var farmaciaInativa = new FarmaciaBuilder().Inativa().Build();
        _farmaciaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(farmaciaInativa);

        var dto = new CreatePedidoDto(1, [new ItemPedidoDto(1, 5)], null);

        // Act
        var act = () => _sut.CreateAsync(dto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*inativa*");
    }

    [Fact(DisplayName = "Create_EstoqueInsuficiente_LancaInvalidOperation")]
    public async Task Create_EstoqueInsuficiente_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var medicamento = CriarMedicamentoComEstoque(1, quantidade: 5); // só 5 disponíveis

        _farmaciaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(farmacia);
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(1)).ReturnsAsync(medicamento);

        var dto = new CreatePedidoDto(1, [new ItemPedidoDto(1, 100)], null); // pede 100

        // Act
        var act = () => _sut.CreateAsync(dto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*insuficiente*");
    }

    [Fact(DisplayName = "Create_MedicamentoVencido_LancaInvalidOperation")]
    public async Task Create_MedicamentoVencido_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var medicamento = CriarMedicamentoComEstoque(1, 100);
        medicamento.Validade = DateTime.UtcNow.AddDays(-1); // vencido

        _farmaciaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(farmacia);
        _medRepoMock.Setup(r => r.GetByIdComEstoqueAsync(1)).ReturnsAsync(medicamento);

        var dto = new CreatePedidoDto(1, [new ItemPedidoDto(1, 10)], null);

        // Act
        var act = () => _sut.CreateAsync(dto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*vencido*");
    }

    // ── STATUS ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "AtualizarStatus_TransicaoValida_AtualizmEAuditora")]
    public async Task AtualizarStatus_TransicaoValida_AtualizaEAuditora()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Pendente;

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);
        _pedidoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).Returns(Task.CompletedTask);
        _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new AtualizarStatusPedidoDto(StatusPedido.Confirmado, null);

        // Act
        var result = await _sut.AtualizarStatusAsync(1, dto, idUsuario: 1);

        // Assert
        result.Status.Should().Be(StatusPedido.Confirmado);
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Pedido", 1,
            "StatusAtualizado", "Pendente", "Confirmado", It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "AtualizarStatus_TransicaoInvalida_LancaInvalidOperation")]
    public async Task AtualizarStatus_TransicaoInvalida_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Entregue; // status final

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);

        var dto = new AtualizarStatusPedidoDto(StatusPedido.Pendente, null); // volta para pendente (inválido)

        // Act
        var act = () => _sut.AtualizarStatusAsync(1, dto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*inválida*");
    }

    [Fact(DisplayName = "AtualizarStatus_Cancelado_DevolveEstoque")]
    public async Task AtualizarStatus_Cancelado_DevolveEstoque()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Pendente;
        pedido.Itens = [new ItemPedido { IdMedicamento = 1, Quantidade = 10, PrecoUnitario = 5m }];

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);
        _pedidoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).Returns(Task.CompletedTask);
        _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _estoqueRepoMock.Setup(r => r.AtualizarQuantidadeAsync(1, 10)).Returns(Task.CompletedTask);
        _estoqueRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new AtualizarStatusPedidoDto(StatusPedido.Cancelado, "Cancelado pelo cliente");

        // Act
        await _sut.AtualizarStatusAsync(1, dto, 1);

        // Assert — deve devolver estoque
        _estoqueRepoMock.Verify(r => r.AtualizarQuantidadeAsync(1, 10), Times.Once);
    }

    // ── DESCONTO ──────────────────────────────────────────────────────────────

    [Fact(DisplayName = "AplicarDesconto_PedidoPendente_AplicaDesconto")]
    public async Task AplicarDesconto_PedidoPendente_AplicaDesconto()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Pendente;
        pedido.ValorTotal = 1000m;

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);
        _pedidoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).Returns(Task.CompletedTask);
        _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new AplicarDescontoDto(10, "Desconto negociado");

        // Act
        var result = await _sut.AplicarDescontoAsync(1, dto, idUsuario: 1);

        // Assert
        result.DescontoAplicado.Should().Be(100m); // 10% de 1000
        result.ValorFinal.Should().Be(900m);
    }

    [Fact(DisplayName = "AplicarDesconto_PedidoExpedido_LancaInvalidOperation")]
    public async Task AplicarDesconto_PedidoExpedido_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Expedido;

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);

        var dto = new AplicarDescontoDto(5, "Tentativa inválida");

        // Act
        var act = () => _sut.AplicarDescontoAsync(1, dto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*pendentes ou confirmados*");
    }

    // ── EMISSÃO NF-e ──────────────────────────────────────────────────────────

    [Fact(DisplayName = "EmitirNfe_PedidoConfirmado_EmiteNotaFiscal")]
    public async Task EmitirNfe_PedidoConfirmado_EmiteNotaFiscal()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Confirmado;

        var nota = new NotaFiscal
        {
            IdNotaFiscal = 1, IdPedido = 1,
            Numero = "NFE-20240101-000001",
            ChaveAcesso = "CHAVE123",
            XmlConteudo = "<xml/>",
            Status = StatusNfe.Autorizada,
            EmitidaEm = DateTime.UtcNow,
            ValorTotal = 500m
        };

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);
        _nfeMock.Setup(s => s.EmitirAsync(pedido)).ReturnsAsync(nota);
        _pedidoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).Returns(Task.CompletedTask);
        _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _sut.EmitirNotaFiscalAsync(1, idUsuario: 1);

        // Assert
        result.Should().NotBeNull();
        result.Numero.Should().Be("NFE-20240101-000001");
        result.Status.Should().Be("Autorizada");
        _auditoriaMock.Verify(a => a.RegistrarAsync(1, "Pedido", 1,
            "NFeEmitida", null, It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact(DisplayName = "EmitirNfe_NfeJaEmitida_LancaInvalidOperation")]
    public async Task EmitirNfe_NfeJaEmitida_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Expedido;
        pedido.NotaFiscal = new NotaFiscal { IdNotaFiscal = 1, Numero = "NFE-JA-EMITIDA" };

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);

        // Act
        var act = () => _sut.EmitirNotaFiscalAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*já emitida*");
    }

    [Fact(DisplayName = "EmitirNfe_PedidoPendente_LancaInvalidOperation")]
    public async Task EmitirNfe_PedidoPendente_LancaInvalidOperation()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedido = CriarPedidoCompleto(1, farmacia);
        pedido.Status = StatusPedido.Pendente;

        _pedidoRepoMock.Setup(r => r.GetByIdComItensAsync(1)).ReturnsAsync(pedido);

        // Act
        var act = () => _sut.EmitirNotaFiscalAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    // ── GET ALL PAGINADO ──────────────────────────────────────────────────────

    [Fact(DisplayName = "GetAll_RetornaResultadoPaginado")]
    public async Task GetAll_RetornaResultadoPaginado()
    {
        // Arrange
        var farmacia = new FarmaciaBuilder().Build();
        var pedidos = new List<Pedido>
        {
            CriarPedidoCompleto(1, farmacia),
            CriarPedidoCompleto(2, farmacia)
        };

        _pedidoRepoMock.Setup(r => r.GetAllPagedAsync(1, 20)).ReturnsAsync(pedidos);
        _pedidoRepoMock.Setup(r => r.CountAllAsync()).ReturnsAsync(2);

        // Act
        var result = await _sut.GetAllAsync(pagina: 1, tamanho: 20);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Pagina.Should().Be(1);
    }

    // ── HELPERS ───────────────────────────────────────────────────────────────

    private static Medicamento CriarMedicamentoComEstoque(int id, int quantidade)
    {
        var med = new MedicamentoBuilder().ComIdFixo(id).Build();
        med.Estoque = new EstoqueBuilder().ComMedicamento(id).ComQuantidade(quantidade).Build();
        return med;
    }

    private static Pedido CriarPedidoCompleto(int id, Farmacia farmacia) => new()
    {
        IdPedido = id,
        IdFarmacia = farmacia.IdFarmacia,
        IdUsuario = 1,
        Farmacia = farmacia,
        Status = StatusPedido.Pendente,
        ValorTotal = 500m,
        DescontoAplicado = 0m,
        CriadoEm = DateTime.UtcNow,
        Itens = []
    };
}
