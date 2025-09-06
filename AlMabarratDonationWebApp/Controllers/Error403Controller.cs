using Microsoft.AspNetCore.Mvc;

namespace AlMabarratDonationWebApp.Controllers
{
    public class Error403Controller : Controller
    {
        public IActionResult Index() // or Show(), or Custom403(), etc.
        {
            return View("Error403");
        }
    }

}
