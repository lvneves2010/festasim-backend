using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.DTOs.Convidados
{
    public class ConvidadoUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public bool? ConfirmacaoPresenca { get; set; }

        [Range(0, 10)]
        public int QuantidadeAcompanhantes { get; set; }

        [MaxLength(300)]
        public string? Observacoes { get; set; }
    }
}