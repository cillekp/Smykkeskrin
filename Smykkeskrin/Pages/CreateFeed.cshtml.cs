using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.Repo; 
using Smykkeskrin.Services;

namespace Smykkeskrin.Pages
{
    public class CreateFeedModel : PageModel
    {
        private readonly FeedService _feedService;
        private readonly IUserRepository _userRepository; //Rolletjek

        public CreateFeedModel(FeedService feedService, IUserRepository userRepository)
        {
            _feedService = feedService;
            _userRepository = userRepository;
        }

        // Vi binder formens felter til disse properties
        [BindProperty]
        public string NewDescription { get; set; } = string.Empty;

        [BindProperty]
        public string? ImagePath { get; set; }

        // Custom fejlbesked 
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            // Sikkerhedstjek: Afvis adgang til siden hvis brugeren ikke er logget ind som VIP
            if (!IsCurrentUserVip())
            {
                return RedirectToPage("/Feed");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            // 1. Hent bruger-ID fra sessionen 
            int? userId = HttpContext.Session.GetInt32("UserId");

            // 2. Sikkerhedstjek: Tjek at brugeren er logget ind og rent faktisk er VIP
            if (!userId.HasValue || !IsCurrentUserVip())
            {
                return RedirectToPage("/Feed");
            }

            // 3. Validering: Tjek om beskrivelsen er tom
            if (string.IsNullOrWhiteSpace(NewDescription))
            {
                ErrorMessage = "Beskrivelsen må ikke være tom.";
                return Page();
            }

            // 4. Opret opslaget via service med den rigtige indloggede brugers ID
            _feedService.CreateFeed(NewDescription, userId.Value, ImagePath);

            // Redirect tilbage til feed-siden når opslaget er gemt
            return RedirectToPage("/Feed");
        }

        // Lille privat hjælpemetode så vi ikke gentager session- og VIP-tjekket i både OnGet og OnPost
        private bool IsCurrentUserVip()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return false;

            var currentUser = _userRepository.GetUserById(userId.Value);
            return currentUser != null && currentUser.UserRole == Smykkeskrin.model.User.Role.Vip;
        }
    }
}