using System.ComponentModel.DataAnnotations;
using FestaSim.Api.Models.Enums;

namespace FestaSim.Api.Dtos.Tarefa
{
    public class TarefaUpdateDto
    {
        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public DateTime DataLimite { get; set; }

        [Required]
        public StatusTarefa Status { get; set; }
    }
}