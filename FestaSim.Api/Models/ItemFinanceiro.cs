using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestaSim.Api.Models
{
    [Table("itens_financeiros")]
    public class ItemFinanceiro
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
        [Column("categoria_id")]
        public int CategoriaFinanceiraId { get; set; }

        [ForeignKey("CategoriaFinanceiraId")]
        public CategoriaFinanceira Categoria { get; set; } = null!;

        [Required]
        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        [Column("valor_previsto")]
        public decimal ValorPrevisto { get; set; }

        [Column("valor_pago")]
        public decimal? ValorPago { get; set; }

        [Column("data_pagamento")]
        public DateTime? DataPagamento { get; set; }
    }
}
