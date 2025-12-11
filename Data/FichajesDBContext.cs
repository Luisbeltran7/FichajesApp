using Microsoft.EntityFrameworkCore;
using FichajesApp.Models;

namespace FichajesApp.Data
{
    public class FichajesDbContext : DbContext
    {
        public FichajesDbContext(DbContextOptions<FichajesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<TipoEventoJornada> TiposEventoJornada { get; set; }
        public DbSet<Fichaje> Fichajes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure TipoEventoJornada primary key
            modelBuilder.Entity<TipoEventoJornada>()
                .HasKey(t => t.TipoEventoId);

            // Configure Fichaje relationships
            modelBuilder.Entity<Fichaje>()
                .HasOne(f => f.Empleado)
                .WithMany(e => e.Fichajes)
                .HasForeignKey(f => f.EmpleadoId);

            modelBuilder.Entity<Fichaje>()
                .HasOne(f => f.TipoEventoJornada)
                .WithMany(t => t.Fichajes)
                .HasForeignKey(f => f.TipoEventoId);
        }
    }
}
