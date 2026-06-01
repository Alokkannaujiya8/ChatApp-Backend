using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(AppUser user);
}
