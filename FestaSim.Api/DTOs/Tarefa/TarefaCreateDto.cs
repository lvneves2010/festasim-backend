using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.Dtos.Tarefa
{
    public class TarefaCreateDto
    {
        [Required]
        public int EventoId { get; set; }

        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public DateTime DataLimite { get; set; }
    }
}