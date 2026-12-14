namespace Aurora.Application.DTOs;

public class TurnoDto
{
    public int Id { get; set; }
    public string PacienteId { get; set; } = "";
    public string PacienteNombre { get; set; } = "";
    public string Especialidad { get; set; } = "";
    public DateOnly Fecha { get; set; }
    public string Hora { get; set; } = "";
    public string Estado { get; set; } = "";
    public string Doctor { get; set; } = "";
    public bool EsUrgencia { get; set; }
}