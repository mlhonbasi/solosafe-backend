using Microsoft.EntityFrameworkCore;
using SoloSafe.Domain.Entities;

namespace SoloSafe.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {

        public DbSet<User> Users => Set<User>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Alarm> Alarms => Set<Alarm>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Email).HasMaxLength(256);
                e.Property(x => x.FullName).HasMaxLength(128);
                e.Property(x => x.PhoneNumber).HasMaxLength(20);
            });

            builder.Entity<Device>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.DeviceIdentifier).IsUnique();
                e.Property(x => x.DeviceIdentifier).HasMaxLength(64);
                e.Property(x => x.Name).HasMaxLength(128);
                e.HasOne(x => x.Owner)
                 .WithMany(u => u.Devices)
                 .HasForeignKey(x => x.OwnerId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Alarm>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Notes).HasMaxLength(512);
                e.HasOne(x => x.Device)
                 .WithMany(d => d.Alarms)
                 .HasForeignKey(x => x.DeviceId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<RefreshToken>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.TokenHash).IsUnique();
                e.HasIndex(x => x.UserId);
                e.Property(x => x.TokenHash)
                    .HasMaxLength(64)
                    .IsRequired();
                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
