using Microsoft.EntityFrameworkCore;
using WebApi.Model;

namespace WebEmMVC.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<FormularioCliente> Formularios { get; set; }
         
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(AppConfig.GetConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {}
    }
}
