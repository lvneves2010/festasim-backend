using FestaSim.Api.Data;
using FestaSim.Api.Dtos.Financeiro.Item;
using FestaSim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/itens-financeiros")]
    public class ItensFinanceirosController : ControllerBase
    {
        private readonly FestaSimDbContext _context;

        public ItensFinanceirosController(FestaSimDbContext context)
        {
            _context = context;
        }

        [HttpGet("evento/{eventoId}")]
        public async Task<ActionResult<IEnumerable<ItemFinanceiroGetDto>>> GetPorEvento(int eventoId)
        {
            var itens = await _context.ItensFinanceiros
                .Include(i => i.Categoria)
                .Where(i => i.EventoId == eventoId)
                .Select(i => new ItemFinanceiroGetDto
                {
                    Id = i.Id,
                    Descricao = i.Descricao,
                    Categoria = i.Categoria.Nome,
                    ValorPrevisto = i.ValorPrevisto,
                    ValorPago = i.ValorPago,
                    DataPagamento = i.DataPagamento
                })
                .ToListAsync();

            return Ok(itens);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ItemFinanceiroCreateDto dto)
        {
            var item = new ItemFinanceiro
            {
                EventoId = dto.EventoId,
                CategoriaFinanceiraId = dto.CategoriaFinanceiraId,
                Descricao = dto.Descricao,
                ValorPrevisto = dto.ValorPrevisto
            };

            _context.ItensFinanceiros.Add(item);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // PUT: api/itens-financeiros/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ItemFinanceiroUpdateDto dto)
        {
            var item = await _context.ItensFinanceiros.FindAsync(id);

            if (item == null)
                return NotFound();

            item.Descricao = dto.Descricao;
            item.ValorPrevisto = dto.ValorPrevisto;
            item.ValorPago = dto.ValorPago;

            // Se marcou como pago, registra a data; se não, limpa
            item.DataPagamento = dto.ValorPago != null
                ? DateTime.UtcNow
                : null;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}