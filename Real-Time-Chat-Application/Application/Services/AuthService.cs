using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Application.Common;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Interfaces;
using Real_Time_Chat_Application.Domain.Entities;

namespace Real_Time_Chat_Application.Application.Services;

public class AuthService(IChatDbContext db, IPasswordService passwords, IJwtTokenService tokens)
{
    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Email) || request.Password.Length < 6)
        {
            return ServiceResult<AuthResponse>.BadRequest("Username, email, and a password of at least 6 characters are required.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var userName = request.UserName.Trim();

        if (await db.Users.AnyAsync(user => user.Email == email || user.UserName == userName))
        {
            return ServiceResult<AuthResponse>.Conflict("A user with this email or username already exists.");
        }

        var user = new AppUser
        {
            UserName = userName,
            Email = email,
            PasswordHash = passwords.HashPassword(request.Password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return ServiceResult<AuthResponse>.Success(ToAuthResponse(user));
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(candidate => candidate.Email == email);

        if (user is null || !passwords.VerifyPassword(request.Password, user.PasswordHash))
        {
            return ServiceResult<AuthResponse>.Unauthorized("Invalid email or password.");
        }

        user.IsOnline = true;
        user.LastSeenAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return ServiceResult<AuthResponse>.Success(ToAuthResponse(user));
    }

    private AuthResponse ToAuthResponse(AppUser user) =>
        new(tokens.CreateToken(user), new UserDto(user.Id, user.UserName, user.Email, user.IsOnline));
}
