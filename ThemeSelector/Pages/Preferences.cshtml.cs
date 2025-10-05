using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace ThemeSelector.Pages
{
    public class PreferencesModel : PageModel
    {
        [BindProperty] public string Theme { get; set; } = "light";
        public void OnGet()
        {
            Theme = Request.Cookies["Theme"];
        }
        public IActionResult OnPost()
        {
            Response.Cookies.Append("Theme", Theme, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
            return RedirectToPage();
        }
    }
}
