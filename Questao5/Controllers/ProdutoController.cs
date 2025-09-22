using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[Route("api/[controller]")]
[ApiController]
public class ProdutoController : ControllerBase
{
    private static List<Produto> produtos = new List<Produto>();

    [HttpPost]
    public IActionResult Criar([FromBody] Produto produto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        produtos.Add(produto);
        return Ok(produto);
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(produtos);
    }
}
