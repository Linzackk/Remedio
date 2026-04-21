using System.ComponentModel.DataAnnotations;
using Remedio.API.Models;

namespace Remedio.API.DTOs;

// ── PEDIDO ────────────────────────────────────────────────────────────────────
public record CreatePedidoDto(
    [Required] int IdFarmacia,
    [Required][MinLength(1)] List<ItemPedidoDto> Itens,
    string? Observacao
);

public record ItemPedidoDto(
    [Required] int IdMedicamento,
    [Required][Range(1, int.MaxValue)] int Quantidade
);

public record AtualizarStatusPedidoDto(
    [Required] StatusPedido NovoStatus,
    string? Observacao
);

public record AplicarDescontoDto(
    [Required][Range(0, 100)] decimal PercentualDesconto,
    [Required] string Justificativa
);

public record PedidoResponseDto(
    int IdPedido,
    string NomeFarmacia,
    string CnpjFarmacia,
    StatusPedido Status,
    DateTime CriadoEm,
    decimal ValorTotal,
    decimal DescontoAplicado,
    decimal ValorFinal,
    string? NumeroNfe,
    List<ItemPedidoResponseDto> Itens
);

public record ItemPedidoResponseDto(
    int IdItemPedido,
    int IdMedicamento,
    string NomeMedicamento,
    string Lote,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);

// ── NOTA FISCAL ───────────────────────────────────────────────────────────────
public record NotaFiscalResponseDto(
    int IdNotaFiscal,
    int IdPedido,
    string Numero,
    string ChaveAcesso,
    string Status,
    DateTime EmitidaEm,
    decimal ValorTotal,
    string XmlConteudo
);

// ── FARMACIA ──────────────────────────────────────────────────────────────────
public record CreateFarmaciaDto(
    [Required][MaxLength(150)] string RazaoSocial,
    [Required][MaxLength(100)] string NomeFantasia,
    [Required][MaxLength(18)] string Cnpj,
    [Required][EmailAddress] string Email,
    string? Telefone,
    string? Endereco,
    string? Cidade,
    [MaxLength(2)] string? Estado,
    string? Cep
);

public record FarmaciaResponseDto(
    int IdFarmacia,
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    string Email,
    string? Telefone,
    string? Cidade,
    string? Estado,
    bool Ativa
);

// ── AUDITORIA ─────────────────────────────────────────────────────────────────
public record AuditoriaResponseDto(
    long IdAuditoria,
    string NomeUsuario,
    string Entidade,
    int EntidadeId,
    string Acao,
    string? ValorAnterior,
    string? ValorNovo,
    string IpOrigem,
    DateTime OcorridoEm
);

// ── PAGINAÇÃO GENÉRICA ────────────────────────────────────────────────────────
public record PagedResultDto<T>(
    List<T> Itens,
    int Total,
    int Pagina,
    int TamanhoPagina,
    int TotalPaginas
);
