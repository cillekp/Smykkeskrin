using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Smykkeskrin.Pages;

public class IndexModel : PageModel
{
    
    public string HeroTitle { get; set; } = "Dit digitale smykkeskrin";
    public void OnGet()
    {
        HeroTitle = "Dit Digitale Smykkeskrin";;
    }
}