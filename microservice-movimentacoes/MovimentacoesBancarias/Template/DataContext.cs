using Microsoft.EntityFrameworkCore;
using MovimentacoesBancarias.Servicos;
using Pagamentos;

namespace Exemplo
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Movimentos> Movimentos { get; set; } = null!;
        public DbSet<Pagamentos.Pagamentos> Pagamentos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movimentos>().HasKey(p => p.Id);
            modelBuilder.Entity<Pagamentos.Pagamentos>().HasKey(p => p.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
