using ChatApp.Application.Common;
using ChatApp.Application.Dtos;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class GroupService(IChatDbContext db)
{
    public async Task<IReadOnlyList<GroupDto>> GetMyGroupsAsync(int currentUserId) =>
        await db.GroupMembers
            .Where(member => member.UserId == currentUserId)
            .OrderBy(member => member.Group!.Name)
            .Select(member => new GroupDto(
                member.Group!.Id,
                member.Group.Name,
                member.Group.Description,
                db.GroupMembers.Count(groupMember => groupMember.GroupId == member.GroupId),
                member.Group.CreatedAt))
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
