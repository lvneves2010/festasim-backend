using System.ComponentModel.DataAnnotations;

namespace FestaSim.Api.DTOs.Convidados
{
    public class ConvidadoCreateDto
    {
        [Required(ErrorMessage = "O evento é obrigatório.")]
        public int EventoId { get; set; }   // 🔑 ESTA PROPRIEDADE ERA OBRIGATÓRIA

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        public bool? ConfirmacaoPresenca { get; set; }

        [Range(0, 10, ErrorMessage = "Quantidade de acompanhantes deve ser entre 0 e 10.")]
        public int QuantidadeAcompanhantes { get; set; }

        [MaxLength(300, ErrorMessage = "Observações podem ter no máximo 300 caracteres.")]
        public string? Observacoes { get; set; }
    }
}