using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Application.Common;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Interfaces;
using Real_Time_Chat_Application.Domain.Entities;

namespace Real_Time_Chat_Application.Application.Services;

public class GroupService(IChatDbContext db)
{
    public async Task<IReadOnlyList<GroupDto>> GetMyGroupsAsync(int currentUserId) =>
        await db.GroupMembers
            .Where(member => member.UserId == currentUserId)
            .Select(member => member.Group!)
            .Select(group => new GroupDto(group.Id, group.Name, group.Description, group.Members.Count, group.CreatedAt))
            .OrderBy(group => group.Name)
            .ToListAsync();

    public async Task<ServiceResult<GroupDto>> CreateGroupAsync(int currentUserId, CreateGroupRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return ServiceResult<GroupDto>.BadRequest("Group name is required.");
        }

        var memberIds = request.MemberIds.Append(currentUserId).Distinct().ToArray();
        var existingUserIds = await db.Users
            .Where(user => memberIds.Contains(user.Id))
            .Select(user => user.Id)
            .ToListAsync();

        var group = new ChatGroup
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            CreatedByUserId = currentUserId,
            Members = existingUserIds.Select(userId => new ChatGroupMember { UserId = userId }).ToList()
        };

        db.Groups.Add(group);
        await db.SaveChangesAsync();

        return ServiceResult<GroupDto>.Success(new GroupDto(group.Id, group.Name, group.Description, group.Members.Count, group.CreatedAt));
    }

    public async Task<ServiceResult> AddMemberAsync(int currentUserId, int groupId, AddGroupMemberRequest request)
    {
        var canManage = await db.GroupMembers.AnyAsync(member => member.GroupId == groupId && member.UserId == currentUserId);
        if (!canManage)
        {
            return ServiceResult.Forbidden();
        }

        var alreadyMember = await db.GroupMembers.AnyAsync(member => member.GroupId == groupId && member.UserId == request.UserId);
        if (alreadyMember)
        {
            return ServiceResult.Success();
        }

        db.GroupMembers.Add(new ChatGroupMember { GroupId = groupId, UserId = request.UserId });
        await db.SaveChangesAsync();

        return ServiceResult.Success();
    }
}
