using Aurora.API.Extensions;
using Aurora.Application.DTOs;
using Aurora.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurora.API.Controllers;

[ApiController]
[Route("api/turnos")]
[Authorize] // En la clase solo exige estar logueado; los roles van en cada método
public class TurnosController : ControllerBase
{
    private readonly ITurnoService _service;
    public TurnosController(ITurnoService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Secretaria,Doctor")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id, User.GetUserId(), User.GetRol()));

    // Paciente: solo sus turnos (el id sale del token, no de un parámetro)
    [HttpGet("mis-turnos")]
    [Authorize(Roles = "Paciente")]
    public async Task<IActionResult> MisTurnos()
        => Ok(await _service.GetMisTurnosAsync(User.GetUserId()));

    // Secretaria y Doctor: turnos de hoy
    [HttpGet("dia")]
    [Authorize(Roles = "Secretaria,Doctor")]
    public async Task<IActionResult> TurnosDelDia()
        => Ok(await _service.GetTurnosDelDiaAsync());

    // Doctor: su propia agenda (el nombre sale del token)
    [HttpGet("mi-agenda")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> MiAgenda()
        => Ok(await _service.GetAgendaDoctorAsync(User.GetNombre()));

    [HttpPost]
    [Authorize(Roles = "Paciente,Secretaria")]
    public async Task<IActionResult> Create([FromBody] CreateTurnoDto dto)
    {
        var creado = await _service.CreateAsync(dto, User.GetUserId(), User.GetRol());
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Secretaria,Doctor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTurnoDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpPut("{id:int}/confirmar")]
    [Authorize(Roles = "Secretaria")]
    public async Task<IActionResult> Confirmar(int id)
    {
        await _service.ConfirmarAsync(id);
        return NoContent();
    }

    [HttpPut("{id:int}/cancelar")]
    [Authorize(Roles = "Secretaria,Paciente")]
    public async Task<IActionResult> Cancelar(int id)
    {
        await _service.CancelarAsync(id, User.GetUserId(), User.GetRol());
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Secretaria")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}