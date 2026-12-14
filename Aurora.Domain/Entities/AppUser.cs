using Microsoft.AspNetCore.Identity;

namespace Aurora.Domain.Entities;

// Identity ya guarda el hash de la contraseña, el email, etc.
public class AppUser : IdentityUser
{
    public string Nombre { get; set; } = "";

    // Relación uno a muchos: un paciente tiene muchos turnos
    public ICollection<Turno> Turnos { get; set; } = new List<Turno>();
}