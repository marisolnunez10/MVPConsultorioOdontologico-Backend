using Aurora.Application.DTOs;
using Aurora.Application.Interfaces;
using Aurora.Domain.Constants;
using Aurora.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Aurora.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(UserManager<AppUser> users, IJwtTokenGenerator jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<AuthResult> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nombre = dto.Nombre
        };

        // Identity hashea la contraseña y valida que el email no esté repetido
        var result = await _users.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return new AuthResult(false, result.Errors.Select(e => e.Description));

        await _users.AddToRoleAsync(user, AppRoles.Paciente);
        return new AuthResult(true, Array.Empty<string>());
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user is null || !await _users.CheckPasswordAsync(user, dto.Password))
            return null;

        var rol = (await _users.GetRolesAsync(user)).FirstOrDefault() ?? AppRoles.Paciente;
        var token = _jwt.Generate(user, rol);
        return new AuthResponseDto(token, new UserDto(user.Id, user.Nombre, user.Email ?? "", rol));
    }

    public async Task<UserDto?> GetByIdAsync(string userId)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return null;

        var rol = (await _users.GetRolesAsync(user)).FirstOrDefault() ?? AppRoles.Paciente;
        return new UserDto(user.Id, user.Nombre, user.Email ?? "", rol);
    }
}