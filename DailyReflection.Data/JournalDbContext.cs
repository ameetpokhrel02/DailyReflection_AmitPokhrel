using Microsoft.EntityFrameworkCore;
using DailyReflection.Data.Models;


namespace DailyReflection.Data
{
    /// <summary>
    /// Entity Framework Core DbContext for the personal journal.
    /// </summary>
    public class JournalDbContext : DbContext
    {
        public DbSet<JournalEntry> JournalEntries { get; set; } = null!;
        public DbSet<UserCredentials> UserCredentials { get; set; } = null!;
        public DbSet<UserThemePreferences> ThemePreferences { get; set; } = null!;

        public JournalDbContext(DbContextOptions<JournalDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure one entry per day
            modelBuilder.Entity<JournalEntry>()
                .HasKey(e => e.Date);

            // Optional: configure string lengths
            modelBuilder.Entity<JournalEntry>()
                .Property(e => e.PrimaryMood)
                .HasMaxLength(50);

            // Configure UserCredentials
            modelBuilder.Entity<UserCredentials>()
                .HasKey(u => u.Id);
            
            // Configure UserThemePreferences
            modelBuilder.Entity<UserThemePreferences>()
                .HasKey(t => t.Id);
        }
    }
}
