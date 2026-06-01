using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Services;

namespace Real_Time_Chat_Application.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController(UserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers() =>
        Ok(await userService.GetUsersAsync());

    [HttpGet("online")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetOnlineUsers() =>
        Ok(await userService.GetOnlineUsersAsync());
}
