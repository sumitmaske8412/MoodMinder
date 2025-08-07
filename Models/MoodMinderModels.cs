using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MoodMinder.Models
{
    public class MoodEntry
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Mood { get; set; } // Emoji or tag
        public string Notes { get; set; } // Optional journal entry
    }

    public class Prompt
    {
        public int Id { get; set; }
        [Required]
        public string Text { get; set; }
        public string Category { get; set; }
    }

    public class UserPrompt
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        [Required]
        public int PromptId { get; set; }
        public Prompt Prompt { get; set; }
        [Required]
        public DateTime Date { get; set; }
        public string Response { get; set; }
    }

    public class JournalEntry
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Content { get; set; }
    }
}
