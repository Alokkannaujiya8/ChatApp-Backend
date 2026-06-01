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
public class MessagesController(MessageService messageService) : ControllerBase
{
    [HttpGet("direct/{userId:int}")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetDirectHistory(int userId) =>
        Ok(await messageService.GetDirectHistoryAsync(GetUserId(), userId));

    [HttpGet("group/{groupId:int}")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetGroupHistory(int groupId) =>
        ToEnumerableActionResult(await messageService.GetGroupHistoryAsync(GetUserId(), groupId));

    [HttpPost("direct")]
    public async Task<ActionResult<MessageDto>> SendDirectMessage(SendDirectMessageRequest request) =>
        ToActionResult(await messageService.SendDirectMessageAsync(GetUserId(), request));

    [HttpPost("group")]
    public async Task<ActionResult<MessageDto>> SendGroupMessage(SendGroupMessageRequest request) =>
        ToActionResult(await messageService.SendGroupMessageAsync(GetUserId(), request));

    [HttpPost("direct/{senderId:int}/read")]
    public async Task<ActionResult<int>> MarkDirectMessagesAsRead(int senderId) =>
        ToCountActionResult(await messageService.MarkDirectMessagesAsReadAsync(GetUserId(), senderId));

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private ActionResult<MessageDto> ToActionResult(ServiceResult<MessageDto> result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.BadRequest => BadRequest(result.Error),
            ServiceResultStatus.Unauthorized => Unauthorized(result.Error),
            ServiceResultStatus.Forbidden => Forbid(),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };

    private ActionResult<IEnumerable<MessageDto>> ToEnumerableActionResult(ServiceResult<IReadOnlyList<MessageDto>> result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.Forbidden => Forbid(),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };

    private ActionResult<int> ToCountActionResult(ServiceResult<int> result) =>
        result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result.Error)
        };
}
