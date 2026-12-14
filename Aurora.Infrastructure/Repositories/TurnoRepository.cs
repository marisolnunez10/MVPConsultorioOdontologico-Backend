using Aurora.Application.Interfaces;
using Aurora.Domain.Constants;
using Aurora.Domain.Entities;
using Aurora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aurora.Infrastructure.Repositories;

public class TurnoRepository : ITurnoRepository
{
    private readonly AppDbContext _context;
    public TurnoRepository(AppDbContext context) => _context = context;

    private IQueryable<Turno> Consulta => _context.Turnos.Include(t => t.Paciente);

    public Task<List<Turno>> GetAllAsync()
        => Consulta.AsNoTracking().OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToListAsync();

    public Task<Turno?> GetByIdAsync(int id)
        => Consulta.FirstOrDefaultAsync(t => t.Id == id);

    public Task<List<Turno>> GetByPacienteAsync(string pacienteId)
        => Consulta.AsNoTracking().Where(t => t.PacienteId == pacienteId)
                   .OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToListAsync();

    public Task<List<Turno>> GetByFechaAsync(DateOnly fecha)
        => Consulta.AsNoTracking().Where(t => t.Fecha == fecha)
                   .OrderBy(t => t.Hora).ToListAsync();

    public Task<List<Turno>> GetByDoctorAsync(string doctor)
        => Consulta.AsNoTracking().Where(t => t.Doctor == doctor)
                   .OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToListAsync();

    public Task<bool> ExisteAsync(string doctor, DateOnly fecha, string hora, int? excluirId = null)
        => _context.Turnos.AnyAsync(t =>
            t.Doctor == doctor && t.Fecha == fecha && t.Hora == hora &&
            t.Estado != EstadoTurno.Cancelado &&
            (excluirId == null || t.Id != excluirId));

    public async Task AddAsync(Turno turno)
    {
        _context.Turnos.Add(turno);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Turno turno)
    {
        _context.Turnos.Update(turno);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Turno turno)
    {
        _context.Turnos.Remove(turno);
        await _context.SaveChangesAsync();
    }
}