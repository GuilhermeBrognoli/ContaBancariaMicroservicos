using ContaBancaria.Servicos;
using Microsoft.EntityFrameworkCore;

namespace Exemplo
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Pagamento> Pagamentos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pagamento>().HasKey(p => p.Id);
            base.OnModelCreating(modelBuilder);
        }
    }
}
