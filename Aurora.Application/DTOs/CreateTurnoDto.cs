using System.ComponentModel.DataAnnotations;

namespace Aurora.Application.DTOs;

public class CreateTurnoDto
{
    // Solo lo usa la Secretaria. Si saca el turno un Paciente, se toma el id de su token.
    public string? PacienteId { get; set; }

    [Required(ErrorMessage = "La especialidad es obligatoria")]
    [StringLength(100)]
    public string Especialidad { get; set; } = "";

    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateOnly Fecha { get; set; }

    [Required(ErrorMessage = "La hora es obligatoria")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "La hora debe tener formato HH:mm")]
    public string Hora { get; set; } = "";

    [Required(ErrorMessage = "El doctor es obligatorio")]
    [StringLength(100)]
    public string Doctor { get; set; } = "";

    public bool EsUrgencia { get; set; }
}