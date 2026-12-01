using System.ComponentModel.DataAnnotations;

namespace ProdutoApi.Dtos;

/// <summary>Dados necessarios para cadastrar um produto.</summary>
public sealed record CreateProdutoRequest
{
    [Range(1, int.MaxValue)]
    public int Codigo { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nome { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Valor { get; init; }
}
