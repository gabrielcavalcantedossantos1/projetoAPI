using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ProdutoApi.Models;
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
    public ActionResult<Produto> Cadastrar([FromBody] Produto produto)
    {
        try
        {
            if (!_produtoService.Cadastrar(produto))
            {
                return Conflict();
            }

            return CreatedAtAction(nameof(Listar), produto);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new { erro = exception.Message });
        }
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<Produto>> Listar()
    {
        return Ok(_produtoService.Listar());
    }

    [HttpPut("{codigo:int}")]
    public ActionResult<Produto> Atualizar(int codigo, [FromBody] Produto produto)
    {
        try
        {
            if (!_produtoService.Atualizar(codigo, produto))
            {
                return NotFound();
            }

            return Ok(new Produto
            {
                Codigo = codigo,
                Nome = produto.Nome,
                Valor = produto.Valor
            });
        }
        catch (ValidationException exception)
        {
            return BadRequest(new { erro = exception.Message });
        }
    }

    [HttpDelete("{codigo:int}")]
    public IActionResult Excluir(int codigo)
    {
        return _produtoService.Excluir(codigo) ? NoContent() : NotFound();
    }
}
