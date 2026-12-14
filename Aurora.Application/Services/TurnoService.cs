using Aurora.Application.DTOs;
using Aurora.Application.Exceptions;
using Aurora.Application.Interfaces;
using Aurora.Domain.Constants;
using Aurora.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Aurora.Application.Services;

public class TurnoService : ITurnoService
{
    private readonly ITurnoRepository _repo;
    private readonly UserManager<AppUser> _users;

    public TurnoService(ITurnoRepository repo, UserManager<AppUser> users)
    {
        _repo = repo;
        _users = users;
    }

    private static TurnoDto Map(Turno t) => new()
    {
        Id = t.Id,
        PacienteId = t.PacienteId,
        PacienteNombre = t.Paciente?.Nombre ?? "",
        Especialidad = t.Especialidad,
        Fecha = t.Fecha,
        Hora = t.Hora,
        Estado = t.Estado,
        Doctor = t.Doctor,
        EsUrgencia = t.EsUrgencia
    };

    private async Task<Turno> ObtenerAsync(int id)
        => await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Turno no encontrado");

    private async Task ValidarHorarioAsync(string doctor, DateOnly fecha, string hora, int? excluirId = null)
    {
        if (fecha < DateOnly.FromDateTime(DateTime.Today))
            throw new BadRequestException("La fecha no puede ser anterior a hoy");

        if (await _repo.ExisteAsync(doctor, fecha, hora, excluirId))
            throw new BadRequestException("Ese doctor ya tiene un turno en ese horario");
    }

    public async Task<List<TurnoDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(Map).ToList();

    public async Task<TurnoDto> GetByIdAsync(int id, string userId, string rol)
    {
        var turno = await ObtenerAsync(id);
        if (rol == AppRoles.Paciente && turno.PacienteId != userId)
            throw new ForbiddenException("No podés ver turnos de otros pacientes");
        return Map(turno);
    }

    public async Task<List<TurnoDto>> GetMisTurnosAsync(string pacienteId)
        => (await _repo.GetByPacienteAsync(pacienteId)).Select(Map).ToList();

    public async Task<List<TurnoDto>> GetTurnosDelDiaAsync()
        => (await _repo.GetByFechaAsync(DateOnly.FromDateTime(DateTime.Today))).Select(Map).ToList();

    public async Task<List<TurnoDto>> GetAgendaDoctorAsync(string doctor)
        => (await _repo.GetByDoctorAsync(doctor)).Select(Map).ToList();

    public async Task<TurnoDto> CreateAsync(CreateTurnoDto dto, string userId, string rol)
    {
        // El paciente siempre saca el turno para sí mismo; la secretaria elige el paciente
        var pacienteId = rol == AppRoles.Paciente ? userId : dto.PacienteId;
        if (string.IsNullOrWhiteSpace(pacienteId))
            throw new BadRequestException("Indicá el paciente del turno");
        if (await _users.FindByIdAsync(pacienteId) is null)
            throw new BadRequestException("El paciente no existe");

        await ValidarHorarioAsync(dto.Doctor, dto.Fecha, dto.Hora);

        var turno = new Turno
        {
            PacienteId = pacienteId,
            Especialidad = dto.Especialidad,
            Fecha = dto.Fecha,
            Hora = dto.Hora,
            Doctor = dto.Doctor,
            EsUrgencia = dto.EsUrgencia,
            Estado = EstadoTurno.Pendiente
        };
        await _repo.AddAsync(turno);

        // Se vuelve a leer para traer el nombre del paciente
        return Map(await ObtenerAsync(turno.Id));
    }

    public async Task UpdateAsync(int id, UpdateTurnoDto dto)
    {
        var turno = await ObtenerAsync(id);
        await ValidarHorarioAsync(dto.Doctor, dto.Fecha, dto.Hora, excluirId: id);

        turno.Especialidad = dto.Especialidad;
        turno.Fecha = dto.Fecha;
        turno.Hora = dto.Hora;
        turno.Doctor = dto.Doctor;
        turno.EsUrgencia = dto.EsUrgencia;
        await _repo.UpdateAsync(turno);
    }

    public async Task ConfirmarAsync(int id)
    {
        var turno = await ObtenerAsync(id);
        if (turno.Estado == EstadoTurno.Cancelado)
            throw new BadRequestException("No se puede confirmar un turno cancelado");

        turno.Estado = EstadoTurno.Confirmado;
        await _repo.UpdateAsync(turno);
    }

    public async Task CancelarAsync(int id, string userId, string rol)
    {
        var turno = await ObtenerAsync(id);
        if (rol == AppRoles.Paciente && turno.PacienteId != userId)
            throw new ForbiddenException("No podés cancelar turnos de otros pacientes");

        turno.Estado = EstadoTurno.Cancelado;
        await _repo.UpdateAsync(turno);
    }

    public async Task DeleteAsync(int id)
    {
        var turno = await ObtenerAsync(id);
        await _repo.DeleteAsync(turno);
    }
}