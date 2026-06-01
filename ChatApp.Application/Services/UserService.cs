using ChatApp.Application.Dtos;
using ChatApp.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class UserService(IChatDbContext db)
{
    public async Task<IReadOnlyList<UserDto>> GetUsersAsync() =>
        await db.Users
            .OrderByDescending(user => user.IsOnline)
            .ThenBy(user => user.UserName)
            .Select(user => new UserDto(user.Id, user.UserName, user.Email, user.Role, user.IsOnline, user.LastSeenAt))
            .ToListAsync();

    public async Task<IReadOnlyList<UserDto>> GetOnlineUsersAsync() =>
        await db.Users
            .Where(user => user.IsOnline)
            .OrderBy(user => user.UserName)
            .Select(user => new UserDto(user.Id, user.UserName, user.Email, user.Role, user.IsOnline, user.LastSeenAt))
            .ToListAsync();
}
