using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AlMabarratDonationWebApp.Controllers
{

    public class AboutController : Controller
    {

        private readonly IStringLocalizer<AboutController> _localizer;

        public AboutController(IStringLocalizer<AboutController> localizer)
        {
            _localizer = localizer;
        }

        public ActionResult Index()
        {


            return View();
        }


    }
}
