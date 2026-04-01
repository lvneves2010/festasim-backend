using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestaSim.Api.Models
{
    [Table("eventos")]
    public class Evento
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column("data_evento")]
        public DateTime DataEvento { get; set; }

        [Column("local")]
        public string? Local { get; set; }

        [Column("observacoes")]
        public string? Observacoes { get; set; }

        [Column("ativo")]
        public bool Ativo { get; set; } = true;

        [Column("data_criacao")]
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}