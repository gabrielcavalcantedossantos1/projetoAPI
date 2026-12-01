using System.ComponentModel.DataAnnotations;
using ProdutoApi.Dtos;
using ProdutoApi.Models;

namespace ProdutoApi.Services;

public sealed class ProdutoService : IProdutoService
{
    private readonly Dictionary<int, Produto> _produtos = [];
    private readonly Lock _lock = new();

    public ProdutoResponse Cadastrar(CreateProdutoRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var produto = new Produto
        {
            Codigo = request.Codigo,
            Nome = request.Nome,
            Valor = request.Valor
        };
        Validar(produto);

        lock (_lock)
        {
            if (_produtos.ContainsKey(produto.Codigo))
            {
                throw new InvalidOperationException("Codigo ja cadastrado.");
            }

            _produtos.Add(produto.Codigo, Copiar(produto));
            return ParaResponse(produto);
        }
    }

    public IReadOnlyCollection<ProdutoResponse> Listar(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_lock)
        {
            return _produtos.Values
                .Select(ParaResponse)
                .OrderBy(produto => produto.Codigo)
                .ToArray();
        }
    }

    public ProdutoResponse? BuscarPorCodigo(int codigo, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_lock)
        {
            return _produtos.TryGetValue(codigo, out var produto)
                ? ParaResponse(produto)
                : null;
        }
    }

    public ProdutoResponse? Atualizar(int codigo, UpdateProdutoRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var produtoAtualizado = new Produto
        {
            Codigo = codigo,
            Nome = request.Nome,
            Valor = request.Valor
        };
        Validar(produtoAtualizado);

        lock (_lock)
        {
            if (!_produtos.ContainsKey(codigo))
            {
                return null;
            }

            _produtos[codigo] = Copiar(produtoAtualizado);
            return ParaResponse(produtoAtualizado);
        }
    }

    public bool Excluir(int codigo, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_lock)
        {
            return _produtos.Remove(codigo);
        }
    }

    private static void Validar(Produto produto)
    {
        Validator.ValidateObject(produto, new ValidationContext(produto), validateAllProperties: true);

        if (produto.Valor <= 0 || produto.Valor > 999999999m)
        {
            throw new ValidationException("O valor do produto deve ser maior que zero.");
        }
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

    private static ProdutoResponse ParaResponse(Produto produto)
    {
        return new ProdutoResponse(produto.Codigo, produto.Nome, produto.Valor);
    }
}
