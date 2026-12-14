using Aurora.API.Extensions;
using Aurora.Application.DTOs;
using Aurora.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurora.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        if (!result.Ok)
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "No se pudo crear la cuenta",
                Detail = string.Join(" ", result.Errors)
            });

        return StatusCode(StatusCodes.Status201Created, new { message = "Cuenta creada" });
    }

    // Devuelve el token en el body: el front lo guarda en una cookie httpOnly
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return result is null
            ? Unauthorized(new ProblemDetails { Status = StatusCodes.Status401Unauthorized, Title = "Email o contraseña incorrectos" })
            : Ok(result);
    }

    // Datos del usuario logueado
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var user = await _auth.GetByIdAsync(User.GetUserId());
        return user is null ? Unauthorized() : Ok(user);
    }
}