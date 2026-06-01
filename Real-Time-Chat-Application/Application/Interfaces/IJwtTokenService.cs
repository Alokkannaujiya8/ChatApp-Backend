using Real_Time_Chat_Application.Domain.Entities;

namespace Real_Time_Chat_Application.Application.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(AppUser user);
}
