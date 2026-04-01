using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.DTOs.Evento
{

    public class EventoUpdateDto
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public DateTime DataEvento { get; set; }

        public string? Local { get; set; }
        public string? Observacoes { get; set; }

        public bool Ativo { get; set; }
    }
}
