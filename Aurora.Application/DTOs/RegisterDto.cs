using System.ComponentModel.DataAnnotations;

namespace Aurora.Application.DTOs;

// Sin campo Rol: quien se registra desde la app siempre es Paciente.
// Secretaria y Doctor se crean en el Seeder.
public class RegisterDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
    public string Password { get; set; } = "";
}