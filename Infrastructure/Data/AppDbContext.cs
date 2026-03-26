using FuncionariosAzure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FuncionariosAzure.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Funcionario> Funcionarios { get; set; }
    }
}


