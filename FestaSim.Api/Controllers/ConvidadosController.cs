using FestaSim.Api.Data;
using FestaSim.Api.Dtos;
using FestaSim.Api.DTOs.Convidados;
using FestaSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConvidadosController : ControllerBase
    {
        private readonly FestaSimDbContext _context;

        public ConvidadosController(FestaSimDbContext context)
        {
            _context = context;
        }

        // GET: api/convidados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConvidadoGetDto>>> GetConvidados()
        {
            var convidados = await _context.Convidados
                .OrderBy(c => c.Nome)
                .Select(c => new ConvidadoGetDto
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Email = c.Email,
                    ConfirmacaoPresenca = c.ConfirmacaoPresenca,
                    QuantidadeAcompanhantes = c.QuantidadeAcompanhantes,
                    Observacoes = c.Observacoes,
                    DataCriacao = c.DataCriacao
                })
                .ToListAsync();

            return Ok(convidados);
        }

        // GET: api/convidados/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ConvidadoGetDto>> GetConvidado(int id)
        {
            var convidado = await _context.Convidados
                .Where(c => c.Id == id)
                .Select(c => new ConvidadoGetDto
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Email = c.Email,
                    ConfirmacaoPresenca = c.ConfirmacaoPresenca,
                    QuantidadeAcompanhantes = c.QuantidadeAcompanhantes,
                    Observacoes = c.Observacoes,
                    DataCriacao = c.DataCriacao
                })
                .FirstOrDefaultAsync();

            if (convidado == null)
                return NotFound();

            return Ok(convidado);
        }

        // GET: api/convidados/evento/1
        [HttpGet("evento/{eventoId}")]
        public async Task<ActionResult<IEnumerable<ConvidadoGetDto>>> GetPorEvento(int eventoId)
        {
            var convidados = await _context.Convidados
                .Where(c => c.EventoId == eventoId)
                .Select(c => new ConvidadoGetDto
                {
                    Id = c.Id,
                    EventoId = c.EventoId,
                    Nome = c.Nome,
                    Email = c.Email,
                    ConfirmacaoPresenca = c.ConfirmacaoPresenca,
                    QuantidadeAcompanhantes = c.QuantidadeAcompanhantes,
                    Observacoes = c.Observacoes,
                    DataCriacao = c.DataCriacao
                })
                .ToListAsync();

            return Ok(convidados);
        }

        // POST: api/convidados
        [HttpPost]
        public async Task<ActionResult<ConvidadoGetDto>> PostConvidado(
            [FromBody] ConvidadoCreateDto dto)
        {
            var convidado = new Convidado
            {
                EventoId = dto.EventoId,
                Nome = dto.Nome,
                Email = dto.Email,
                ConfirmacaoPresenca = dto.ConfirmacaoPresenca,
                QuantidadeAcompanhantes = dto.QuantidadeAcompanhantes,
                Observacoes = dto.Observacoes
            };

            _context.Convidados.Add(convidado);
            await _context.SaveChangesAsync();

            var result = new ConvidadoGetDto
            {
                Id = convidado.Id,
                EventoId = convidado.EventoId,
                Nome = convidado.Nome,
                Email = convidado.Email,
                ConfirmacaoPresenca = convidado.ConfirmacaoPresenca,
                QuantidadeAcompanhantes = convidado.QuantidadeAcompanhantes,
                Observacoes = convidado.Observacoes,
                DataCriacao = convidado.DataCriacao
            };

            return CreatedAtAction(nameof(GetConvidado), new { id = convidado.Id }, result);
        }

        // PUT: api/convidados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutConvidado(
            int id,
            [FromBody] ConvidadoUpdateDto dto)
        {
            var convidado = await _context.Convidados.FindAsync(id);

            if (convidado == null)
                return NotFound();

            convidado.Nome = dto.Nome;
            convidado.Email = dto.Email;
            convidado.ConfirmacaoPresenca = dto.ConfirmacaoPresenca;
            convidado.QuantidadeAcompanhantes = dto.QuantidadeAcompanhantes;
            convidado.Observacoes = dto.Observacoes;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/convidados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConvidado(int id)
        {
            var convidado = await _context.Convidados.FindAsync(id);

            if (convidado == null)
                return NotFound();

            _context.Convidados.Remove(convidado);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}