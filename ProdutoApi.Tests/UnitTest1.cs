using System.ComponentModel.DataAnnotations;
using ProdutoApi.Dtos;
using ProdutoApi.Services;

namespace ProdutoApi.Tests;

public sealed class ProdutoServiceTests
{
    [Fact]
    public void Cadastrar_DeveAdicionarProduto()
    {
        var service = new ProdutoService();

        var produto = service.Cadastrar(new CreateProdutoRequest
        {
            Codigo = 1,
            Nome = "Teclado",
            Valor = 150m
        });

        Assert.Equal(1, produto.Codigo);
        Assert.Equal("Teclado", produto.Nome);
        Assert.Single(service.Listar());
    }

    [Fact]
    public void Cadastrar_CodigoDuplicado_DeveLancarConflito()
    {
        var service = new ProdutoService();
        var request = new CreateProdutoRequest
        {
            Codigo = 1,
            Nome = "Teclado",
            Valor = 150m
        };

        service.Cadastrar(request);

        Assert.Throws<InvalidOperationException>(() => service.Cadastrar(request));
    }

    [Fact]
    public void Cadastrar_NomeInvalido_DeveLancarValidationException()
    {
        var service = new ProdutoService();

        Assert.Throws<ValidationException>(() => service.Cadastrar(new CreateProdutoRequest
        {
            Codigo = 2,
            Nome = "A",
            Valor = 50m
        }));
    }

    [Fact]
    public void Atualizar_ProdutoExistente_DeveRetornarDadosAtualizados()
    {
        var service = new ProdutoService();
        service.Cadastrar(new CreateProdutoRequest
        {
            Codigo = 1,
            Nome = "Mouse",
            Valor = 80m
        });

        var atualizado = service.Atualizar(1, new UpdateProdutoRequest
        {
            Nome = "Mouse Gamer",
            Valor = 120m
        });

        Assert.NotNull(atualizado);
        Assert.Equal("Mouse Gamer", atualizado.Nome);
        Assert.Equal(120m, atualizado.Valor);
    }

    [Fact]
    public void Excluir_ProdutoInexistente_DeveRetornarFalse()
    {
        var service = new ProdutoService();

        Assert.False(service.Excluir(999));
    }
}
