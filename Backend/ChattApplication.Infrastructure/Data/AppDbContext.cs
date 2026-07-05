using ChattApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;



namespace ChattApplication.Infrastructure.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


public DbSet<User> Users => Set<User>();
public DbSet<Chat> Chats => Set<Chat>();
public DbSet<ChatMember> ChatMembers => Set<ChatMember>();
public DbSet<Message> Messages => Set<Message>();
public DbSet<MessageStatus> MessageStatuses => Set<MessageStatus>();
public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // User configuration
    modelBuilder.Entity<User>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Email).IsUnique();
        entity.HasIndex(e => e.UserName).IsUnique();
        entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
        entity.Property(e => e.UserName).IsRequired().HasMaxLength(30);
        entity.Property(e => e.PasswordHash).IsRequired();
        entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
        entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
    });

    // Chat configuration
    modelBuilder.Entity<Chat>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(100);
        entity.HasOne(e => e.GroupAdmin)
            .WithMany()
            .HasForeignKey(e => e.GroupAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    });

    // ChatMember configuration
    modelBuilder.Entity<ChatMember>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.ChatId, e.UserId }).IsUnique();
        entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
        entity.HasOne(e => e.Chat)
            .WithMany(c => c.Members)
            .HasForeignKey(e => e.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.User)
            .WithMany(u => u.ChatMemberships)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    });

    // Message configuration
    modelBuilder.Entity<Message>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Content).IsRequired();
        entity.HasOne(e => e.Chat)
            .WithMany(c => c.Messages)
            .HasForeignKey(e => e.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.Sender)
            .WithMany(u => u.SentMessages)
            .HasForeignKey(e => e.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ReplyTo)
            .WithMany()
            .HasForeignKey(e => e.ReplyToId)
            .OnDelete(DeleteBehavior.Restrict);
    });

    // MessageStatus configuration
    modelBuilder.Entity<MessageStatus>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.MessageId, e.UserId }).IsUnique();
        entity.HasOne(e => e.Message)
            .WithMany(m => m.Statuses)
            .HasForeignKey(e => e.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.User)
            .WithMany(u => u.MessageStatuses)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    });

    // RefreshToken configuration
    modelBuilder.Entity<RefreshToken>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    });

    // Global query filters for soft delete
    modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
    modelBuilder.Entity<Chat>().HasQueryFilter(e => !e.IsDeleted);
    modelBuilder.Entity<Message>().HasQueryFilter(e => !e.IsDeleted);
}

public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    // Auto-update UpdatedAt for modified entities
    foreach (var entry in ChangeTracker.Entries<BaseEntity>())
    {
        if (entry.State == EntityState.Modified)
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }

    return await base.SaveChangesAsync(cancellationToken);
}

}