using ExamenFinalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Pelicula> Peliculas { get; set; }
    }
}