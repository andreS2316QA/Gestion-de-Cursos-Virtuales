using Gestion_de_Cursos_Virtuales.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestion_de_Cursos_Virtuales.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cursos> Cursos { get; set; }
    }
}
