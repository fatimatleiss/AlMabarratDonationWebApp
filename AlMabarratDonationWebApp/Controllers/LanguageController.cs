
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
namespace AlMabarratDonationWebApp.Controllers
{
    public class LanguageController : Controller
    {
        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
                );
            }

            // Redirect back to the same page or home
            return LocalRedirect(returnUrl ?? "/");
        }
    }
}