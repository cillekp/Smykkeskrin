using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.model;
using Smykkeskrin.Repo;

namespace Smykkeskrin.Pages
{
    public class EditFeedModel : PageModel
    {
        private readonly IFeedRepository _feedRepository;
        private readonly IUserRepository _userRepository;

        public EditFeedModel(IFeedRepository feedRepository, IUserRepository userRepository)
        {
            _feedRepository = feedRepository;
            _userRepository = userRepository;
        }

        [BindProperty]
        public Feed FeedItem { get; set; }

        public IActionResult OnGet(int id)
        {
            if (!HasEditPermission())
            {
                RedirectToPage("/Feed");
            }

            FeedItem = _feedRepository.GetFeedById(id);
            if (FeedItem == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!HasEditPermission())
            {
                RedirectToPage("/Feed");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _feedRepository.UpdateFeed(FeedItem);
            return RedirectToPage("/FeedDetails", new { id = FeedItem.postId });
        }

        private bool HasEditPermission()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return false;
            }

            var currentUser = _userRepository.GetUserById(userId.Value);
            return currentUser != null &&
                   (currentUser.UserRole == model.User.Role.Vip || currentUser.UserRole == model.User.Role.Admin);
        }
    }
}
