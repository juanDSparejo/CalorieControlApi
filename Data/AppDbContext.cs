using Microsoft.EntityFrameworkCore;
using CalorieControlApi.Models;

namespace CalorieControlApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Comida> Comidas { get; set; }

        public DbSet<Objetivo> Objetivos { get; set; }

        public DbSet<TipoComida> TiposComida { get; set; }

        public DbSet<ActividadFisica> ActividadFisica { get; set; }
    }

}