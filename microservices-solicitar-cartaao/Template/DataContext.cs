using ContaBancaria;
using Microsoft.EntityFrameworkCore;

namespace Exemplo
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Conta> Contas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Conta>().HasKey(p => p.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}

namespace ContaBancaria
{
    public class Conta
    {
        public int Id { get; set; }
        public string Titular { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
    }
}
