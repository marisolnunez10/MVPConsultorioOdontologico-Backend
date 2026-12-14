using Aurora.Domain.Entities;

namespace Aurora.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string Generate(AppUser user, string rol);
}