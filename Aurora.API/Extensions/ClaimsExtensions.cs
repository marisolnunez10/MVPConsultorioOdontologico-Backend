using System.Security.Claims;

namespace Aurora.API.Extensions;

public static class UserClaimsExtensions
{
    public static string GetUserId(this ClaimsPrincipal user) => user.FindFirst("sub")?.Value ?? "";
    public static string GetNombre(this ClaimsPrincipal user) => user.FindFirst("name")?.Value ?? "";
    public static string GetRol(this ClaimsPrincipal user) => user.FindFirst("role")?.Value ?? "";
}