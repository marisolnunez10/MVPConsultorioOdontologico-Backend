using Aurora.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Aurora.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Turno> Turnos => Set<Turno>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>()
            .Property(u => u.Nombre).IsRequired().HasMaxLength(100);

        builder.Entity<Turno>(e =>
        {
            // Uno a muchos: un paciente (AppUser) tiene muchos turnos
            e.HasOne(t => t.Paciente)
             .WithMany(u => u.Turnos)
             .HasForeignKey(t => t.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(t => new { t.Doctor, t.Fecha, t.Hora });
        });
    }
}