using Microsoft.AspNetCore.Http; // God skik at have med til Session-metoder
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.model;
using Smykkeskrin.Repo;
using Smykkeskrin.Services;
using System.Collections.Generic;

namespace Smykkeskrin.Pages
{
    public class FeedModel : PageModel
    {
        private readonly FeedService _feedService;
        private readonly IUserRepository _userRepository;

        public FeedModel(FeedService feedService, IUserRepository userRepository)
        {
            _feedService = feedService;
            _userRepository = userRepository;
        }

        // Lokal liste med alle opslag som HTML-siden kan løbe igennem
        public IEnumerable<Feed> Feeds { get; set; } = new List<Feed>();

        // Holder styr på om bruger er VIP (til knap)
        public bool IsVip { get; set; }

        // Denne metode kører, når feed-siden indlæses (HTTP GET)
        public void OnGet()
        {
            // Hent alle opslag 
            Feeds = _feedService.GetAllFeeds();

            // 1. Hent brugerens ID fra sessionen
            int? userId = HttpContext.Session.GetInt32("UserId");

            // 2. Tjek om der rent faktisk er en bruger logget ind i sessionen
            if (userId.HasValue)
            {
                var currentUser = _userRepository.GetUserById(userId.Value);

                if (currentUser != null && currentUser.UserRole == Smykkeskrin.model.User.Role.Vip)
                {
                    IsVip = true;
                }
            }
        }
    }
}