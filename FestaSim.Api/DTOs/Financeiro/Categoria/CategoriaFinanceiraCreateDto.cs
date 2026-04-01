using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.Dtos.Financeiro.Categoria
{
    public class CategoriaFinanceiraCreateDto
    {
        [Required]
        public int EventoId { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;
    }
}