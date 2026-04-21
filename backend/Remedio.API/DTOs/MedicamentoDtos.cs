using System.ComponentModel.DataAnnotations;
using Remedio.API.Models;

namespace Remedio.API.DTOs;

// ── MEDICAMENTO ───────────────────────────────────────────────────────────────
public record MedicamentoResponseDto(
    int IdMedicamento,
    string Nome,
    string? Descricao,
    string? Dosagem,
    string? Fabricante,
    string Lote,
    DateTime Validade,
    string Categoria,
    decimal PrecoUnitario,
    bool Ativo,
    int QuantidadeEstoque
);

public record CreateMedicamentoDto(
    [Required][MaxLength(150)] string Nome,
    string? Descricao,
    string? Dosagem,
    string? Fabricante,
    [Required][MaxLength(50)] string Lote,
    [Required] DateTime Validade,
    [Required] int IdCategoria,
    [Required][Range(0.01, double.MaxValue)] decimal PrecoUnitario,
    [Required][Range(0, int.MaxValue)] int QuantidadeInicial,
    int EstoqueMinimo = 0
);

public record UpdateMedicamentoDto(
    string? Nome,
    string? Descricao,
    string? Dosagem,
    string? Fabricante,
    string? Lote,
    DateTime? Validade,
    int? IdCategoria,
    decimal? PrecoUnitario
);

// ── ESTOQUE ───────────────────────────────────────────────────────────────────
public record EstoqueResponseDto(
    int IdEstoque,
    int IdMedicamento,
    string NomeMedicamento,
    string Lote,
    DateTime Validade,
    int Quantidade,
    int EstoqueMinimo,
    bool AbaixoDoMinimo,
    DateTime AtualizadoEm
);

public record AjusteEstoqueDto(
    [Required] int IdMedicamento,
    [Required][Range(1, int.MaxValue)] int Quantidade,
    [Required] TipoMovimentacao Tipo,
    string? Observacao
);

// ── ALERTA ────────────────────────────────────────────────────────────────────
public record AlertaResponseDto(
    int IdAlerta,
    int IdMedicamento,
    string NomeMedicamento,
    string Lote,
    string Tipo,
    string Mensagem,
    bool Ativo,
    DateTime CriadoEm
);

// ── CATEGORIA ─────────────────────────────────────────────────────────────────
public record CategoriaResponseDto(int IdCategoria, string Nome);
public record CreateCategoriaDto([Required][MaxLength(100)] string Nome);
