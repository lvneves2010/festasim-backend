using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.Dtos.Financeiro.Item
{
    public class ItemFinanceiroUpdateDto
    {
        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public decimal ValorPrevisto { get; set; }

        public decimal? ValorPago { get; set; }
    }
}