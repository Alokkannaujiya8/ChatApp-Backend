using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Interfaces;

namespace Real_Time_Chat_Application.Application.Services;

public class UserService(IChatDbContext db)
{
    public async Task<IReadOnlyList<UserDto>> GetUsersAsync() =>
        await db.Users
            .OrderByDescending(user => user.IsOnline)
            .ThenBy(user => user.UserName)
            .Select(user => new UserDto(user.Id, user.UserName, user.Email, user.IsOnline))
            .ToListAsync();

    public async Task<IReadOnlyList<UserDto>> GetOnlineUsersAsync() =>
        await db.Users
            .Where(user => user.IsOnline)
            .OrderBy(user => user.UserName)
            .Select(user => new UserDto(user.Id, user.UserName, user.Email, user.IsOnline))
            .ToListAsync();
}
