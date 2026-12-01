using ProdutoApi.Dtos;

namespace ProdutoApi.Services;

public interface IProdutoService
{
    ProdutoResponse Cadastrar(CreateProdutoRequest request, CancellationToken cancellationToken = default);

    IReadOnlyCollection<ProdutoResponse> Listar(CancellationToken cancellationToken = default);

    ProdutoResponse? BuscarPorCodigo(int codigo, CancellationToken cancellationToken = default);

    ProdutoResponse? Atualizar(int codigo, UpdateProdutoRequest request, CancellationToken cancellationToken = default);

    bool Excluir(int codigo, CancellationToken cancellationToken = default);
}
