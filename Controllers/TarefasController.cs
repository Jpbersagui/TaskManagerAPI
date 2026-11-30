using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers;

[ApiController]
[Route("api/tarefas")]
public class TarefasController : ControllerBase
{
    private static readonly List<Tarefa> tarefas = new List<Tarefa>
        {
            new Tarefa { Id = 1, Titulo = "Estudar C#", Concluida = false},
            new Tarefa { Id = 2, Titulo = "Ir à academia", Concluida = true}
        };

    [HttpGet]
    public IActionResult ListarTarefas()
    {

        return Ok(tarefas);
    }

    [HttpPost]
    public IActionResult AdicionarTarefa([FromBody] Tarefa tarefa)
    {
        tarefas.Add(tarefa);

        return Ok(tarefa);
    }
}