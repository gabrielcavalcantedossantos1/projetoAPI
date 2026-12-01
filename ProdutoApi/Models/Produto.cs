using System.ComponentModel.DataAnnotations;

namespace ProdutoApi.Models;

public sealed class Produto
{
    [Range(1, int.MaxValue)]
    public int Codigo { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Valor { get; set; }
}
