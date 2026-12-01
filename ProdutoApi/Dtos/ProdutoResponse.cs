namespace ProdutoApi.Dtos;

/// <summary>Representa um produto retornado pela API.</summary>
public sealed record ProdutoResponse(int Codigo, string Nome, decimal Valor);
