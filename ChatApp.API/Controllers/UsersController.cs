using ChatApp.Application.Dtos;
using ChatApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers;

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

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/users")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsersForAdmin() =>
        Ok(await userService.GetUsersAsync());
}
