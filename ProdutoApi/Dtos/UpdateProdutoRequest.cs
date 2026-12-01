using System.ComponentModel.DataAnnotations;

namespace ProdutoApi.Dtos;

/// <summary>Dados necessarios para atualizar um produto existente.</summary>
public sealed record UpdateProdutoRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nome { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Valor { get; init; }
}
