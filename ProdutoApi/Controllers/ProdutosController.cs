using Microsoft.AspNetCore.Mvc;
using ProdutoApi.Dtos;
using ProdutoApi.Services;

namespace ProdutoApi.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    [HttpPost]
    public ActionResult<ProdutoResponse> Cadastrar(
        [FromBody] CreateProdutoRequest request,
        CancellationToken cancellationToken)
    {
        var produto = _produtoService.Cadastrar(request, cancellationToken);

        return CreatedAtAction(
            nameof(BuscarPorCodigo),
            new { codigo = produto.Codigo },
            produto);
    }

    [HttpGet]
    [ProducesResponseType<ProdutoResponse[]>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<ProdutoResponse>> Listar(CancellationToken cancellationToken)
    {
        return Ok(_produtoService.Listar(cancellationToken));
    }

    [HttpGet("{codigo:int}")]
    [ProducesResponseType<ProdutoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProdutoResponse> BuscarPorCodigo(
        int codigo,
        CancellationToken cancellationToken)
    {
        var produto = _produtoService.BuscarPorCodigo(codigo, cancellationToken);
        return produto is null
            ? NotFound()
            : Ok(produto);
    }

    [HttpPut("{codigo:int}")]
    [ProducesResponseType<ProdutoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ProdutoResponse> Atualizar(
        int codigo,
        [FromBody] UpdateProdutoRequest request,
        CancellationToken cancellationToken)
    {
        var produto = _produtoService.Atualizar(codigo, request, cancellationToken);
        return produto is null
            ? NotFound()
            : Ok(produto);
    }

    [HttpDelete("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int codigo, CancellationToken cancellationToken)
    {
        return _produtoService.Excluir(codigo, cancellationToken)
            ? NoContent()
            : NotFound();
    }
}
