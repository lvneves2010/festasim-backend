using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestaSim.Api.Models
{
    [Table("convidados")]
    public class Convidado
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("evento_id")]
        public int EventoId { get; set; }

        [ForeignKey("EventoId")]
        public Evento Evento { get; set; } = null!;

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("confirmacao_presenca")]
        public bool? ConfirmacaoPresenca { get; set; }

        [Column("quantidade_acompanhantes")]
        public int QuantidadeAcompanhantes { get; set; }

        [Column("observacoes")]
        public string? Observacoes { get; set; }

        [Column("data_criacao")]
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}