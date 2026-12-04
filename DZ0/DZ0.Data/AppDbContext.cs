using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DZ0.Data;

public class AppDbContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Quest> Quests => Set<Quest>();
    public DbSet<Booking> Bookings => Set<Booking>();

    public static string DbPath
    {
        get
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "dz0.db"); 
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Team)
            .WithMany(t => t.Bookings)
            .HasForeignKey(b => b.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Quest)
            .WithMany(q => q.Bookings)
            .HasForeignKey(b => b.QuestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}