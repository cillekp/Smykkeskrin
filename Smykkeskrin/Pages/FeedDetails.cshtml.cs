using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.model;
using Smykkeskrin.Repo;
using Smykkeskrin.Services;

public class FeedDetailsModel : PageModel
{
    private readonly IFeedRepository _feedRepository;
    private readonly IUserRepository _userRepository;
    private readonly FeedService _feedService;

    public FeedDetailsModel(IFeedRepository feedRepository, IUserRepository userRepository, FeedService feedService)
    {
        _feedRepository = feedRepository;
        _userRepository = userRepository;
        _feedService = feedService;
    }

    public Feed FeedItem { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }

    public IActionResult OnGet(int id)
    {
        FeedItem = _feedRepository.GetFeedById(id);

        if (FeedItem == null)
        {
            return NotFound(); //Hvis siden ikke findes, vises 404 not found
        }
        SetRolePermissions();
        return Page();
    }

    public IActionResult OnPostDelete(int id)
    {
        SetRolePermissions();

        if (!CanDelete)
        {
            return Forbid();
        }

        _feedService.DeleteFeed(id);
        return RedirectToPage("/Feed");
    }

    private void SetRolePermissions()
    {
        CanEdit = false;
        CanDelete = false;

        // Tjek om brugeren må redigere eller slette (VIP eller Admin)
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

                if (currentUser.UserRole == Smykkeskrin.model.User.Role.Admin)
                {
                    CanDelete = true;
                }

            }
        }
    }

}
