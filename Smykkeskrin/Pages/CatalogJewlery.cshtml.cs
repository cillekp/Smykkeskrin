using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Smykkeskrin.Service;
using Smykkeskrin.model;
using Smykkeskrin.Model;

namespace Smykkeskrin.Pages;

public class CatalogJewlery : PageModel
{
    private readonly JewleryService _jewleryService;

    public CatalogJewlery(JewleryService jewleryservice)
    {
        _jewleryService = jewleryservice;
    }

    public List<Jewlery> Jewleries { get; set; } = new();
    
    public void OnGet()
    {
        Jewleries = _jewleryService.GetAllJewleries();
    }
    public IActionResult OnPostAddToSkrin(int jewelryId)
    {
        // 1. Hent brugerens ID fra Session (forudsætter at du gemmer "UserId" ved login)
        int? userId = HttpContext.Session.GetInt32("UserId");

        // 2. Sikkerhedstjek: Hvis userId er null, er brugeren ikke logget ind!
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        // 3. Kald servicen (vi bruger .Value, fordi userId er en nullable int?)
        _jewleryService.AddJewleryToUser(userId.Value, jewelryId);

        // 4. Genindlæs katalog-siden (eller send dem til "Mit Skrin")
        return RedirectToPage();
    }
    
}
