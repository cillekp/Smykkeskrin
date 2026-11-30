using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.Model;
using Smykkeskrin.Service;

namespace Smykkeskrin.Pages;

public class MyJewelry : PageModel
{
    private readonly JewleryService _jewleryService;
    private readonly UserService _userService;

    public MyJewelry(JewleryService jewleryService, UserService userService)
    {
        _jewleryService = jewleryService;
        _userService = userService;
    }
    public string CurrentUsername { get; set; }
    public List<Jewlery> MyJewleryList { get; set; } = new List<Jewlery>();
    
    // IActionResult fordi vi ikke bare viser siden uden at stille spørgsmål (redirect)
    public IActionResult OnGet()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        string? username = HttpContext.Session.GetString("Username");
        
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }
        CurrentUsername = username;
        
        MyJewleryList = _jewleryService.GetJewleryByUserId(userId.Value);

        return Page();
    }
    
    public IActionResult OnPostRemove(int jewleryId)
    {
        // 1. Tjek hvem der er logget ind via Session
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToPage("/Login");
        }
        
        _jewleryService.RemoveJewleryFromUser(userId.Value, jewleryId);
        
        return RedirectToPage();
    }
    
    
}