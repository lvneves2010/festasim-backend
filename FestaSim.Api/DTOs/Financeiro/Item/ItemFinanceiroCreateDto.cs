using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.Dtos.Financeiro.Item
{
    public class ItemFinanceiroCreateDto
    {
        [Required]
        public int EventoId { get; set; }

        [Required]
        public int CategoriaFinanceiraId { get; set; }

        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public decimal ValorPrevisto { get; set; }
    }
}