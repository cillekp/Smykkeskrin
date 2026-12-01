using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.Services;

namespace Smykkeskrin.Pages
{
    public class CreateFeedModel : PageModel
    {
        private readonly FeedService _feedService;

        public CreateFeedModel(FeedService feedService)
        {
            _feedService = feedService;
        }

        //Vi binder formens felter til disse properties
        [BindProperty]
        public string NewDescription { get; set; } = string.Empty;

        [BindProperty]
        public string? ImagePath { get; set; }

        //Custom fejlbesked 
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Viser formularen
        }
        public IActionResult OnPost() 
        {
            // Validering: Tjek om beskrivelsen er tom
            if (string.IsNullOrWhiteSpace(NewDescription))
            {
                ErrorMessage = "Beskrivelsen må ikke være tom.";
                return Page();
            }

            int currentUserId = 9; // Test-bruger (VIP)

            // Opret opslaget via service
            _feedService.CreateFeed(NewDescription, currentUserId);

            // Redirect tilbage til feed-siden når opslaget er gemt
            return RedirectToPage("/Feed");
        }
    }
}
