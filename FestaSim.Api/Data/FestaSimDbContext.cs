using Microsoft.EntityFrameworkCore;
using FestaSim.Api.Models;

namespace FestaSim.Api.Data
{
    public class FestaSimDbContext : DbContext
    {
        public FestaSimDbContext(DbContextOptions<FestaSimDbContext> options)
            : base(options)
        {
        }

        public DbSet<Convidado> Convidados { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<CategoriaFinanceira> CategoriasFinanceiras { get; set; }
        public DbSet<ItemFinanceiro> ItensFinanceiros { get; set; }
    }
}