using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Domain.Entities;

namespace Real_Time_Chat_Application.Application.Interfaces;

public interface IChatDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<ChatMessage> Messages { get; }
    DbSet<ChatGroup> Groups { get; }
    DbSet<ChatGroupMember> GroupMembers { get; }

    Task<int> SaveChangesAsync();
}
