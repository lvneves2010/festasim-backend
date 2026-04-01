namespace FestaSim.Api.Dtos.Financeiro.Item
{
    public class ItemFinanceiroGetDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal ValorPrevisto { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }
    }
}