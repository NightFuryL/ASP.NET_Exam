using Amtlis.Models;
using Microsoft.EntityFrameworkCore;

namespace Amtlis.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Channel> Channels => Set<Channel>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(30);
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);

            entity.HasOne(u => u.Channel)
                .WithOne(c => c.User)
                .HasForeignKey<Channel>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Channel>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.UserId).IsUnique();
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Handle).IsRequired().HasMaxLength(50);
            entity.HasIndex(c => c.Handle).IsUnique();
            entity.Property(c => c.Bio).HasMaxLength(1000);
            entity.Property(c => c.AvatarUrl).HasMaxLength(500);
            entity.Property(c => c.BannerUrl).HasMaxLength(500);
            entity.Property(c => c.AccentColorHex).HasMaxLength(7);

            entity.HasMany(c => c.Videos)
                .WithOne(v => v.Channel)
                .HasForeignKey(v => v.ChannelId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.Subscriptions)
                .WithOne(s => s.Channel)
                .HasForeignKey(s => s.ChannelId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Title).IsRequired().HasMaxLength(200);
            entity.Property(v => v.Description).HasMaxLength(5000);
            entity.Property(v => v.VideoUrl).IsRequired().HasMaxLength(500);
            entity.Property(v => v.ThumbnailUrl).HasMaxLength(500);

            entity.HasQueryFilter(v => !v.IsDeleted);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(s => new { s.SubscriberUserId, s.ChannelId });

            entity.HasOne(s => s.SubscriberUser)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.SubscriberUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
