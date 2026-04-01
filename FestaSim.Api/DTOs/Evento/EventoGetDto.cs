namespace FestaSim.Api.Dtos.Evento
{
    public class EventoGetDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataEvento { get; set; }
        public string? Local { get; set; }
        public string? Observacoes { get; set; }
        public bool Ativo { get; set; }
    }
}