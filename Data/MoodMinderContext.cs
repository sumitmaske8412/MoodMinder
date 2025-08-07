using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoodMinder.Models;
using Microsoft.AspNetCore.Identity;

namespace MoodMinder.Data
{
    public class MoodMinderContext : IdentityDbContext<IdentityUser>
    {
        public MoodMinderContext(DbContextOptions<MoodMinderContext> options)
            : base(options)
        {
        }

        public DbSet<MoodEntry> MoodEntries { get; set; }
        public DbSet<Prompt> Prompts { get; set; }
        public DbSet<UserPrompt> UserPrompts { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
    }
}
