using Aurora.Domain.Constants;
using Aurora.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Aurora.Infrastructure.Data;

public static class Seeder
{
    private const string DemoPassword = "Aurora123";
    private const string NombreDoctor = "Dr. Carlos";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<AppUser>>();

        foreach (var rol in new[] { AppRoles.Paciente, AppRoles.Secretaria, AppRoles.Doctor })
            if (!await roles.RoleExistsAsync(rol))
                await roles.CreateAsync(new IdentityRole(rol));

        var ana = await CrearUsuarioAsync(users, "Ana Paciente", "paciente@aurora.com", AppRoles.Paciente);
        var juan = await CrearUsuarioAsync(users, "Juan Perez", "juan@aurora.com", AppRoles.Paciente);
        var maria = await CrearUsuarioAsync(users, "Maria Lopez", "maria@aurora.com", AppRoles.Paciente);
        await CrearUsuarioAsync(users, "Sofi Secretaria", "secre@aurora.com", AppRoles.Secretaria);
        await CrearUsuarioAsync(users, NombreDoctor, "doctor@aurora.com", AppRoles.Doctor);

        if (!await db.Turnos.AnyAsync())
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            db.Turnos.AddRange(
                new Turno { PacienteId = ana.Id, Especialidad = "Limpieza", Fecha = hoy, Hora = "10:00", Estado = EstadoTurno.Confirmado, Doctor = NombreDoctor },
                new Turno { PacienteId = ana.Id, Especialidad = "Ortodoncia", Fecha = hoy, Hora = "12:00", Estado = EstadoTurno.Pendiente, Doctor = NombreDoctor },
                new Turno { PacienteId = juan.Id, Especialidad = "Extracción", Fecha = hoy, Hora = "16:00", Estado = EstadoTurno.Pendiente, Doctor = NombreDoctor, EsUrgencia = true },
                new Turno { PacienteId = maria.Id, Especialidad = "Control", Fecha = hoy, Hora = "17:45", Estado = EstadoTurno.Pendiente, Doctor = NombreDoctor }
            );
            await db.SaveChangesAsync();
        }
    }

    private static async Task<AppUser> CrearUsuarioAsync(UserManager<AppUser> users, string nombre, string email, string rol)
    {
        var existente = await users.FindByEmailAsync(email);
        if (existente is not null) return existente;

        var user = new AppUser { UserName = email, Email = email, Nombre = nombre, EmailConfirmed = true };
        var result = await users.CreateAsync(user, DemoPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException("No se pudo crear el usuario demo: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, rol);
        return user;
    }
}