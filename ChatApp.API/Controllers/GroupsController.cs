using System.Security.Claims;
using ChatApp.Application.Common;
using ChatApp.Application.Dtos;
using ChatApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GroupsController(GroupService groupService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetMyGroups() =>
        Ok(await groupService.GetMyGroupsAsync(GetUserId()));

    [HttpPost]
    public async Task<ActionResult<GroupDto>> CreateGroup(CreateGroupRequest request) =>
        ToActionResult(await groupService.CreateGroupAsync(GetUserId(), request));

    [HttpPost("{groupId:int}/members")]
    public async Task<IActionResult> AddMember(int groupId, AddGroupMemberRequest request) =>
        ToActionResult(await groupService.AddMemberAsync(GetUserId(), groupId, request));

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private ActionResult<GroupDto> ToActionResult(ServiceResult<GroupDto> result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.BadRequest => BadRequest(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };

    private IActionResult ToActionResult(ServiceResult result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => NoContent(),
            ServiceResultStatus.Forbidden => Forbid(),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };
}
