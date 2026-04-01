namespace FestaSim.Api.Dtos
{
    public class ConvidadoGetDto
    {
        public int Id { get; set; }

        public int EventoId { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool? ConfirmacaoPresenca { get; set; }

        public int QuantidadeAcompanhantes { get; set; }

        public string? Observacoes { get; set; }

        public DateTime DataCriacao { get; set; }
    }
}