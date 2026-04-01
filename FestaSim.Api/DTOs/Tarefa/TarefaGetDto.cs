using FestaSim.Api.Models.Enums;

namespace FestaSim.Api.Dtos.Tarefa
{
    public class TarefaGetDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataLimite { get; set; }
        public StatusTarefa Status { get; set; }
    }
}