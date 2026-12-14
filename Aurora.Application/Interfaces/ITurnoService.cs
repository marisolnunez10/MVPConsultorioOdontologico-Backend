using Aurora.Application.DTOs;

namespace Aurora.Application.Interfaces;

public interface ITurnoService
{
    Task<List<TurnoDto>> GetAllAsync();
    Task<TurnoDto> GetByIdAsync(int id, string userId, string rol);
    Task<List<TurnoDto>> GetMisTurnosAsync(string pacienteId);
    Task<List<TurnoDto>> GetTurnosDelDiaAsync();
    Task<List<TurnoDto>> GetAgendaDoctorAsync(string doctor);
    Task<TurnoDto> CreateAsync(CreateTurnoDto dto, string userId, string rol);
    Task UpdateAsync(int id, UpdateTurnoDto dto);
    Task ConfirmarAsync(int id);
    Task CancelarAsync(int id, string userId, string rol);
    Task DeleteAsync(int id);
}