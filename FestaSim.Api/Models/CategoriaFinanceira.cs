using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestaSim.Api.Models
{
    [Table("categorias_financeiras")]
    public class CategoriaFinanceira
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
    }
}
