using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[Route("api/[controller]")]
[ApiController]
public class AlunoController : ControllerBase
{
    private static List<Aluno> alunos = new List<Aluno>();

    [HttpPost]
    public IActionResult Criar([FromBody] Aluno aluno)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        alunos.Add(aluno);
        return Ok(aluno);
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(alunos);
    }
}
