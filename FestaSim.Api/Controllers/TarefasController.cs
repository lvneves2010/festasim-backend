using FestaSim.Api.Data;
using FestaSim.Api.Dtos.Tarefa;
using FestaSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly FestaSimDbContext _context;

        public TarefasController(FestaSimDbContext context)
        {
            _context = context;
        }

        // GET: api/tarefas/evento/1
        [HttpGet("evento/{eventoId}")]
        public async Task<ActionResult<IEnumerable<TarefaGetDto>>> GetTarefasPorEvento(int eventoId)
        {
            var tarefas = await _context.Tarefas
                .Where(t => t.EventoId == eventoId)
                .OrderBy(t => t.DataLimite)
                .Select(t => new TarefaGetDto
                {
                    Id = t.Id,
                    Descricao = t.Descricao,
                    DataLimite = t.DataLimite,
                    Status = t.Status
                })
                .ToListAsync();

            return Ok(tarefas);
        }

        // POST: api/tarefas
        [HttpPost]
        public async Task<IActionResult> PostTarefa(TarefaCreateDto dto)
        {
            var tarefa = new Tarefa
            {
                EventoId = dto.EventoId,
                Descricao = dto.Descricao,
                DataLimite = DateTime.SpecifyKind(dto.DataLimite, DateTimeKind.Utc)
            };

            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();


            return CreatedAtAction(
                nameof(GetTarefasPorEvento),
                new { eventoId = tarefa.EventoId },
                tarefa.Id
            );

        }

        // PUT: api/tarefas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarefa(int id, TarefaUpdateDto dto)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            tarefa.Descricao = dto.Descricao;
            tarefa.DataLimite = dto.DataLimite;
            tarefa.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/tarefas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarefa(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}