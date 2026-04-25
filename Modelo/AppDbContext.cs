using Microsoft.EntityFrameworkCore;

namespace WebApiDemo.Modelo
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PacientesTriajeAdelyn> PacientesTriajeAdelyn { get; set; }
    }
}