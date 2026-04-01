using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FestaSim.Api.Models.Enums;

namespace FestaSim.Api.Models
{
    [Table("tarefas")]
    public class Tarefa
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
        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        [Column("data_limite")]
        public DateTime DataLimite { get; set; }

        [Required]
        [Column("status")]
        public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;

        [Column("data_criacao")]
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}