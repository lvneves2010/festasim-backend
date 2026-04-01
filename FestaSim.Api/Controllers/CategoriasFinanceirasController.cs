using FestaSim.Api.Data;
using FestaSim.Api.Dtos.Financeiro.Categoria;
using FestaSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/categorias-financeiras")]
    public class CategoriasFinanceirasController : ControllerBase
    {
        private readonly FestaSimDbContext _context;

        public CategoriasFinanceirasController(FestaSimDbContext context)
        {
            _context = context;
        }

        [HttpGet("evento/{eventoId}")]
        public async Task<ActionResult<IEnumerable<CategoriaFinanceiraGetDto>>> GetPorEvento(int eventoId)
        {
            var categorias = await _context.CategoriasFinanceiras
                .Where(c => c.EventoId == eventoId)
                .Select(c => new CategoriaFinanceiraGetDto
                {
                    Id = c.Id,
                    Nome = c.Nome
                })
                .ToListAsync();

            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CategoriaFinanceiraCreateDto dto)
        {
            var categoria = new CategoriaFinanceira
            {
                EventoId = dto.EventoId,
                Nome = dto.Nome
            };

            _context.CategoriasFinanceiras.Add(categoria);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}