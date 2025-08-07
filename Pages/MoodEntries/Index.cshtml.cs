using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MoodMinder.Pages.MoodEntries
{
    public class IndexModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public IndexModel(MoodMinderContext context)
        {
            _context = context;
        }
        public IList<MoodEntry> MoodEntries { get; set; }
        public async Task OnGetAsync()
        {
            MoodEntries = await _context.MoodEntries.ToListAsync();
        }
    }
}
