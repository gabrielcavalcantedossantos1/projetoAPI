using System.ComponentModel.DataAnnotations;
using ProdutoApi.Models;

namespace ProdutoApi.Services;

public class ProdutoService : IProdutoService
{
    private readonly Dictionary<int, Produto> _produtos = [];

    public bool Cadastrar(Produto produto)
    {
        Validar(produto);

        if (_produtos.ContainsKey(produto.Codigo))
        {
            return false;
        }

        _produtos.Add(produto.Codigo, Copiar(produto));
        return true;
    }

    public IReadOnlyCollection<Produto> Listar()
    {
        return _produtos.Values.Select(produto => Copiar(produto)).ToArray();
    }

    public bool Atualizar(int codigo, Produto produto)
    {
        if (!_produtos.ContainsKey(codigo))
        {
            return false;
        }

        var produtoAtualizado = Copiar(produto, codigo);
        Validar(produtoAtualizado);
        _produtos[codigo] = produtoAtualizado;
        return true;
    }

    public bool Excluir(int codigo)
    {
        return _produtos.Remove(codigo);
    }

    private static void Validar(Produto produto)
    {
        Validator.ValidateObject(produto, new ValidationContext(produto), validateAllProperties: true);
    }

    private static Produto Copiar(Produto produto, int? codigo = null)
    {
        return new Produto
        {
            Codigo = codigo ?? produto.Codigo,
            Nome = produto.Nome,
            Valor = produto.Valor
        };
    }
}
