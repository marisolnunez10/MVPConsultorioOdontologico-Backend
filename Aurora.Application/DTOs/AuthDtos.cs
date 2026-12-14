namespace Aurora.Application.DTOs;

// Lo que devuelve la API sobre un usuario (nunca el hash de la contraseña)
public record UserDto(string Id, string Nombre, string Email, string Rol);

// Respuesta del login: el front guarda el token en una cookie httpOnly
public record AuthResponseDto(string Token, UserDto User);

public record AuthResult(bool Ok, IEnumerable<string> Errors);