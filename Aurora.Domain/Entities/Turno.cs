using System.ComponentModel.DataAnnotations;
using Aurora.Domain.Constants;

namespace Aurora.Domain.Entities;

public class Turno
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string PacienteId { get; set; } = "";
    public AppUser? Paciente { get; set; }

    [Required, StringLength(100)]
    public string Especialidad { get; set; } = "";

    public DateOnly Fecha { get; set; }

    [Required, StringLength(5)]
    public string Hora { get; set; } = ""; // "HH:mm"

    [Required, StringLength(20)]
    public string Estado { get; set; } = EstadoTurno.Pendiente;

    [Required, StringLength(100)]
    public string Doctor { get; set; } = "";

    public bool EsUrgencia { get; set; }
}