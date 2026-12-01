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
        private readonly IFeedRepository _feedRepository;
        private readonly IUserRepository _userRepository;

        public FeedModel(FeedService feedService, IFeedRepository feedRepository, IUserRepository userRepository)
        {
            _feedService = feedService;
            _feedRepository = feedRepository;
            _userRepository = userRepository;
        }

        // Lokal liste med alle opslag som HTML-siden kan løbe igennem
        public IEnumerable<Feed> Feeds { get; set; } = new List<Feed>();

        // Holder styr på om den indloggede test-bruger er VIP (til knap-synlighed i HTML)
        public bool IsVip { get; set; }

        // Denne metode kører, når feed-siden indlæses (HTTP GET)
        public void OnGet()
        {
            // Hent alle opslag (sortering klares i bagvedliggende lag)
            Feeds = _feedService.GetAllFeeds();

            // Hent test-bruger (ID 9 = VIP) for at styre UI-synlighed
            var currentUser = _userRepository.GetUserById(9);

            if (currentUser != null && currentUser.UserRole == Smykkeskrin.model.User.Role.Vip)
            {
                IsVip = true;
            }
        }
    }
}