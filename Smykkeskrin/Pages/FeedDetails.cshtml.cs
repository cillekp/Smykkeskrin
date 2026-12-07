using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.model;
using Smykkeskrin.Repo;

public class FeedDetailsModel : PageModel
{
    private readonly IFeedRepository _feedRepository;
    private readonly IUserRepository _userRepository;

    public FeedDetailsModel(IFeedRepository feedRepository, IUserRepository userRepository)
    {
        _feedRepository = feedRepository;
        _userRepository = userRepository;
    }

    public Feed FeedItem { get; set; }
    public bool CanEdit { get; set; }

    public IActionResult OnGet(int id)
    {
        FeedItem = _feedRepository.GetById(id);

        if (FeedItem == null)
        {
            return NotFound(); //Hvis siden ikke findes, vises 404 not found
        }

        // Tjek om brugeren må redigere (VIP eller Admin)
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId.HasValue)
        {
            var currentUser = _userRepository.GetUserById(userId.Value);

            if (currentUser != null)
            {
                if (currentUser.UserRole == Smykkeskrin.model.User.Role.Vip ||
                    currentUser.UserRole == Smykkeskrin.model.User.Role.Admin)
                {
                    CanEdit = true;
                }
            }
        }

        return Page();
    }

}
