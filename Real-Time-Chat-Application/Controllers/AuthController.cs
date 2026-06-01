using Microsoft.AspNetCore.Mvc;
using Real_Time_Chat_Application.Application.Common;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Services;

namespace Real_Time_Chat_Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request) =>
        ToActionResult(await authService.RegisterAsync(request));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request) =>
        ToActionResult(await authService.LoginAsync(request));

    private ActionResult<AuthResponse> ToActionResult(ServiceResult<AuthResponse> result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.BadRequest => BadRequest(result.Error),
            ServiceResultStatus.Conflict => Conflict(result.Error),
            ServiceResultStatus.Unauthorized => Unauthorized(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };
}
