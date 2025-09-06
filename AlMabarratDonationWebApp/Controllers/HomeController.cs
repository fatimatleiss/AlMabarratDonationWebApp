using AlMabarratDonationWebApp.Application.Campaigns.Queries.AlMabarratDonationWebApp.Application.Campaigns.Queries;
using AlMabarratDonationWebApp.Application.Donors.Queries;
using AlMabarratDonationWebApp.Application.Orphans.Queries;
using AlMabarratDonationWebApp.Application.Sponsorships.Queries;
using AlMabarratDonationWebApp.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
namespace AlMabarratDonationWebApp.Controllers
{

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;
        private readonly IEmailSender _emailSender;


        public HomeController(ILogger<HomeController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;

        }

        public async Task<IActionResult> Index()
        {
            var donorCount = await _mediator.Send(new GetDonorCountQuery());
            var orphanCount = await _mediator.Send(new GetOrphanCountQuery());
            var sponsorshipCount = await _mediator.Send(new GetSponsorshipCountQuery());
            var campaignsCount = await _mediator.Send(new GetActiveCampaignsCountQuery()); // NEW

            ViewBag.DonorCount = donorCount;
            ViewBag.OrphanCount = orphanCount;
            ViewBag.SponsorshipCount = sponsorshipCount;
            ViewBag.CampaignsCount = campaignsCount; // NEW

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> TestEmail()
        {
            await _emailSender.SendEmailAsync("associationalmabarrat@gmail.com", "Test Subject", "<p>This is a test email.</p>");
            return Content("Test email sent!");
        }

        [AllowAnonymous]
        public IActionResult Error403()
        {
            return View("Error403");
        }

    }


}
