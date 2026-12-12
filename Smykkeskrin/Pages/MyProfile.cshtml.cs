using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Smykkeskrin.model;
using Smykkeskrin.Service;

namespace Smykkeskrin.Pages;

public class MyProfileModel : PageModel
{
    private readonly UserService _userService;
    private readonly JewleryService _jewleryService;

    public MyProfileModel(UserService userService,  JewleryService jewleryService)
    {
        _userService = userService;
        _jewleryService = jewleryService;
    }
    
    [BindProperty]
    public User CurrentUser { get; set; } = new User();
    
    public string CurrentRole { get; set; } = string.Empty;
    public List<model.User> AllUsers { get; set; } = new List<model.User>();
    public int SavedJewelryCount { get; set; }
    
    
    public IActionResult OnGet()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        User? userIdFromDb = _userService.GetUserById(userId.Value);
        if (userIdFromDb == null)
        {
            return RedirectToPage("/Login");
        }
        CurrentUser = userIdFromDb;
        CurrentRole = HttpContext.Session.GetString("Role");

        if (CurrentUser.UserRole == model.User.Role.Admin)
        {
            AllUsers= _userService.GetAllUsers();
        }
        SavedJewelryCount = _jewleryService.GetJewleryByUserId(userId.Value).Count;


        return Page();
    }

    public IActionResult OnPostUpdateUser()
    {
        int? userid = HttpContext.Session.GetInt32("UserId");
        if (userid == null)
        {
            return RedirectToPage("/Login");
        }
        CurrentUser.Id = userid.Value;
        _userService.UpdateUser(CurrentUser);
        HttpContext.Session.SetString("Username", CurrentUser.Username);
        return RedirectToPage("/MyProfile");
    }
    


    public IActionResult OnPostUpdateRole(int targetUserId, model.User.Role newRole)
    {
        int? userid = HttpContext.Session.GetInt32("UserId");
        if (userid == null)
        {
            return RedirectToPage("/Login");
        }
        var loggedInUser = _userService.GetUserById(userid.Value);
        if (loggedInUser == null || loggedInUser.UserRole != model.User.Role.Admin)
        {
            return RedirectToPage("/Login");
        }
        
        _userService.UpdateRole(targetUserId, newRole); 
        
        return RedirectToPage("/MyProfile");
    }
    
    
}

    
