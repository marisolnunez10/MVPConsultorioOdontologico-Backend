using Aurora.Domain.Entities;

namespace Aurora.Application.Interfaces;

public interface ITurnoRepository
{
    Task<List<Turno>> GetAllAsync();
    Task<Turno?> GetByIdAsync(int id);
    Task<List<Turno>> GetByPacienteAsync(string pacienteId);
    Task<List<Turno>> GetByFechaAsync(DateOnly fecha);
    Task<List<Turno>> GetByDoctorAsync(string doctor);
    Task<bool> ExisteAsync(string doctor, DateOnly fecha, string hora, int? excluirId = null);
    Task AddAsync(Turno turno);
    Task UpdateAsync(Turno turno);
    Task DeleteAsync(Turno turno);
}