using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Smykkeskrin.Pages;

public class IndexModel : PageModel
{
    
    public string CardTitle { get; set; } = "Dit digitale smykkeskrin";
    public void OnGet()
    {
        CardTitle = "Dit Digitale Smykkeskrin";;
    }
}