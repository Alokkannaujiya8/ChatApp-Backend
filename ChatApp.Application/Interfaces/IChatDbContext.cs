using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Interfaces;

public interface IChatDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<ChatMessage> Messages { get; }
    DbSet<ChatGroup> Groups { get; }
    DbSet<ChatGroupMember> GroupMembers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
