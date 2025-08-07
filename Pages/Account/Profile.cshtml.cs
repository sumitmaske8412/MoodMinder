using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MoodMinder.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        public ProfileModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }
        public IdentityUser UserInfo { get; set; }
        [BindProperty]
        public bool DailyReminder { get; set; }
        public string Message { get; set; }
        public async Task OnGetAsync()
        {
            UserInfo = await _userManager.GetUserAsync(User);
            // Load DailyReminder from user settings (not implemented)
        }
        public async Task<IActionResult> OnPostAsync()
        {
            // Save DailyReminder to user settings (not implemented)
            Message = "Settings saved.";
            await OnGetAsync();
            return Page();
        }
    }
}
