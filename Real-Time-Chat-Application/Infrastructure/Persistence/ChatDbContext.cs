using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Application.Interfaces;
using Real_Time_Chat_Application.Domain.Entities;

namespace Real_Time_Chat_Application.Infrastructure.Persistence;

public class ChatDbContext(DbContextOptions<ChatDbContext> options) : DbContext(options), IChatDbContext
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<ChatMessage> Messages => Set<ChatMessage>();
    public DbSet<ChatGroup> Groups => Set<ChatGroup>();
    public DbSet<ChatGroupMember> GroupMembers => Set<ChatGroupMember>();

    public Task<int> SaveChangesAsync() => base.SaveChangesAsync();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.UserName)
            .IsUnique();

        modelBuilder.Entity<ChatMessage>()
            .HasOne(message => message.Sender)
            .WithMany(user => user.SentMessages)
            .HasForeignKey(message => message.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatMessage>()
            .HasOne(message => message.Recipient)
            .WithMany()
            .HasForeignKey(message => message.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatGroupMember>()
            .HasIndex(member => new { member.GroupId, member.UserId })
            .IsUnique();

        modelBuilder.Entity<ChatGroupMember>()
            .HasOne(member => member.Group)
            .WithMany(group => group.Members)
            .HasForeignKey(member => member.GroupId);

        modelBuilder.Entity<ChatGroupMember>()
            .HasOne(member => member.User)
            .WithMany(user => user.GroupMemberships)
            .HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatGroup>()
            .HasOne(group => group.CreatedByUser)
            .WithMany()
            .HasForeignKey(group => group.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
