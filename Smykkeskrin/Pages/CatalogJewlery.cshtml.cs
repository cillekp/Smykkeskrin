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
    
    public Jewlery.JewleryType? SelectedType { get; set; }
    
    public List<string> SelectedMaterials { get; set; } = new List<string>();
    public List<string> SelectedBrands { get; set; } = new List<string>();
    public double? MaxPrice { get; set; }
    
    
    public void OnGet(Jewlery.JewleryType? type = null, List<string>? materials = null, List<string>? brands = null, double? maxPrice = default )
    {
        Jewleries = _jewleryService.GetJewleries();

        SelectedType = type;
        
        if (type != null)
        {
            Jewleries = Jewleries.Where(j => j.Type == type).ToList();
        }
        
        SelectedMaterials = materials ?? new List<string>();
        SelectedBrands = brands ?? new List<string>();
        MaxPrice = maxPrice;
        
        Jewleries = _jewleryService.FilterJewlery(type, materials, brands, MaxPrice);
        
        
        // Hvis ingen filtre er valgt overhovedet, så hent bare alle smykker direkte!
        if (type == null && SelectedMaterials.Count == 0 && SelectedBrands.Count == 0 && maxPrice == null)
        {
            Jewleries = _jewleryService.GetJewleries();
        }
        else
        {
            Jewleries = _jewleryService.FilterJewlery(type, SelectedMaterials, SelectedBrands, maxPrice);
        }
        
    }
    public IActionResult OnPostAddToSkrin(int jewleryId)
    {
        // 1. Hent brugerens ID fra Session (forudsætter at du gemmer "UserId" ved login)
        int? userId = HttpContext.Session.GetInt32("UserId");

        // 2. Sikkerhedstjek: Hvis userId er null, er brugeren ikke logget ind!
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        // 3. Kald servicen (vi bruger .Value, fordi userId er en nullable int?)
        _jewleryService.AddJewleryToUser(userId.Value, jewleryId);

        // 4. Genindlæs katalog-siden (eller send dem til "Mit Skrin")
        return RedirectToPage();
    }
    
   
    
}
