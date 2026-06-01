namespace ChatApp.Application.Dtos;

public record RegisterRequest(string UserName, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, UserDto User);
public record UserDto(int Id, string UserName, string Email, string Role, bool IsOnline, DateTime? LastSeenAt);
