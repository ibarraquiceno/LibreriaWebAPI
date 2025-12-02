using Libreria.Dominio;
using Libreria.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Libros> Libros { get; set; }
        public DbSet<Autores> Autores { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Estudiantes> Estudiantes { get; set; }

        public DbSet<Prestamos> Prestamos { get; set; }
    }
}
