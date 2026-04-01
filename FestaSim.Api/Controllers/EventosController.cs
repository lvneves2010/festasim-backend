using FestaSim.Api.Data;
using FestaSim.Api.Dtos;
using FestaSim.Api.Dtos.Evento;
using FestaSim.Api.DTOs.Evento;
using FestaSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly FestaSimDbContext _context;

        public EventosController(FestaSimDbContext context)
        {
            _context = context;
        }

        // GET: api/eventos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoGetDto>>> GetEventos()
        {
            var eventos = await _context.Eventos
                .OrderByDescending(e => e.DataEvento)
                .Select(e => new EventoGetDto
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    DataEvento = e.DataEvento,
                    Local = e.Local,
                    Observacoes = e.Observacoes,
                    Ativo = e.Ativo
                })
                .ToListAsync();

            return Ok(eventos);
        }

        // GET: api/eventos/ativo
        [HttpGet("ativo")]
        public async Task<ActionResult<EventoGetDto>> GetEventoAtivo()
        {
            var evento = await _context.Eventos
                .Where(e => e.Ativo)
                .OrderByDescending(e => e.DataEvento)
                .Select(e => new EventoGetDto
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    DataEvento = e.DataEvento,
                    Local = e.Local,
                    Observacoes = e.Observacoes,
                    Ativo = e.Ativo
                })
                .FirstOrDefaultAsync();

            if (evento == null)
                return NotFound();

            return Ok(evento);
        }

        // POST: api/eventos
        [HttpPost]
        public async Task<ActionResult<EventoGetDto>> PostEvento(EventoCreateDto dto)
        {
            var evento = new Evento
            {
                Nome = dto.Nome,
                DataEvento = DateTime.SpecifyKind(dto.DataEvento, DateTimeKind.Utc),
                Local = dto.Local,
                Observacoes = dto.Observacoes,
                Ativo = true
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            var result = new EventoGetDto
            {
                Id = evento.Id,
                Nome = evento.Nome,
                DataEvento = evento.DataEvento,
                Local = evento.Local,
                Observacoes = evento.Observacoes,
                Ativo = evento.Ativo
            };

            return CreatedAtAction(nameof(GetEventos), new { id = evento.Id }, result);
        }

        // PUT: api/eventos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvento(int id, EventoUpdateDto dto)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
                return NotFound();

            evento.Nome = dto.Nome;
            evento.DataEvento = DateTime.SpecifyKind(dto.DataEvento, DateTimeKind.Utc);
            evento.Local = dto.Local;
            evento.Observacoes = dto.Observacoes;
            evento.Ativo = dto.Ativo;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}