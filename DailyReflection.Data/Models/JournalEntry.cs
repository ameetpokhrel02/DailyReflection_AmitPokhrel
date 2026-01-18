using System;

namespace DailyReflection.Data.Models
{
    /// <summary>
    /// Represents a single journal entry in the personal diary.
    /// </summary>
    public class JournalEntry
    {
        public DateOnly Date { get; set; }  // Primary key
        public string? Title { get; set; }
        public string Content { get; set; } = string.Empty;
        public string PrimaryMood { get; set; } = string.Empty;
        public string? SecondaryMood1 { get; set; }
        public string? SecondaryMood2 { get; set; }
        public string? Tags { get; set; }  // Comma-separated
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public int WordCount { get; set; }

        // Soft-delete fields
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
