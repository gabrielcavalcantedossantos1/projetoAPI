using ProdutoApi.Models;

namespace ProdutoApi.Services;

public interface IProdutoService
{
    bool Cadastrar(Produto produto);

    IReadOnlyCollection<Produto> Listar();

    bool Atualizar(int codigo, Produto produto);

    bool Excluir(int codigo);
}
