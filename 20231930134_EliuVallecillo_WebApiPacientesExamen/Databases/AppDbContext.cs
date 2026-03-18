using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;
using Microsoft.EntityFrameworkCore;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Databases
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Paciente> Pacientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Paciente>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.NombreCompleto).HasMaxLength(500).IsRequired();
                entity.Property(p => p.NumeroIdentidad).HasMaxLength(20).IsRequired();
                entity.Property(p => p.Telefono).HasMaxLength(10).IsRequired();
                entity.Property(p => p.Activo).HasDefaultValue(true);
            });
        }
    }
}
