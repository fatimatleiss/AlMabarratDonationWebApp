using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Controllers
{
    public class SponsorshipController : Controller
    {
        private readonly ISponsorshipService _sponsorshipService;
        private readonly ISponsorshipRequestService _sponsorshipRequestService;
        private readonly ISponsorshipSettingsService _sponsorshipSettingsService;
        private readonly ILogger<SponsorshipController> _logger;

        public SponsorshipController(
            ISponsorshipRequestService sponsorshipRequestService,
            ISponsorshipSettingsService settingsService,
            ISponsorshipService sponsorshipService,
            ILogger<SponsorshipController> logger)
        {
            _sponsorshipRequestService = sponsorshipRequestService ?? throw new ArgumentNullException(nameof(sponsorshipRequestService));
            _sponsorshipSettingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
            _sponsorshipService = sponsorshipService ?? throw new ArgumentNullException(nameof(sponsorshipService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Loading sponsorship index page.");
            var settings = await _sponsorshipSettingsService.GetSettingsAsync();
            ViewBag.SponsorshipSettings = settings;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CreateSponsorshipRequestDto dto)
        {
            _logger.LogInformation("Received sponsorship request submission.");

            decimal amountToUse = 0;

            if (dto.Amount?.ToLower() == "custom")
            {
                if (!dto.CustomAmount.HasValue || dto.CustomAmount <= 0)
                {
                    ModelState.AddModelError("CustomAmount", "Please enter a valid custom amount greater than zero.");
                    _logger.LogWarning("Invalid custom amount entered: {CustomAmount}", dto.CustomAmount);
                }
                else
                {
                    amountToUse = dto.CustomAmount.Value;
                }
            }
            else
            {
                if (!decimal.TryParse(dto.Amount, out amountToUse) || amountToUse <= 0)
                {
                    ModelState.AddModelError("Amount", "Please select a valid amount or enter a valid custom amount.");
                    _logger.LogWarning("Invalid amount entered: {Amount}", dto.Amount);
                }
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Sponsorship request model state invalid.");
                var settings = await _sponsorshipSettingsService.GetSettingsAsync();
                ViewBag.SponsorshipSettings = settings;
                return View(dto);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                _logger.LogWarning("Unauthorized sponsorship request attempt: no user ID.");
                TempData["Warning"] = "You cannot apply for a sponsorship without being registered.";
                return Redirect("/Identity/Account/Login");
            }

            dto.RequestedOn = DateTime.Now;
            dto.IsHandled = false;
            dto.Amount = amountToUse.ToString();

            try
            {
                await _sponsorshipRequestService.CreateSponsorshipRequestAsync(dto, userId);
                _logger.LogInformation("Sponsorship request created successfully for user {UserId} with amount {Amount}.", userId, amountToUse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create sponsorship request for user {UserId}.", userId);
                TempData["Error"] = "There was an error submitting your request. Please try again later.";
                return View(dto);
            }

            TempData["Success"] = "Your sponsorship request has been submitted.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> List(string status = "Active")
        {
            _logger.LogInformation("Admin/staff requested sponsorship list.");

            var sponsorships = await _sponsorshipService.GetAllAsync();

            // Filter based on the status parameter
            List<SponsorshipDto> filtered;
            if (string.IsNullOrEmpty(status) || status == "All")
            {
                filtered = sponsorships;
                ViewBag.CurrentStatus = "All";
            }
            else
            {
                filtered = sponsorships.Where(s =>
                    (status == "Active" && s.Status == "Active") ||
                    (status == "Pending" && s.Status == "Pending") ||
                    (status == "Cancelled" && s.Status == "Cancelled")
                ).ToList();
                ViewBag.CurrentStatus = status;
            }

            return View(filtered);
        }

      

        [HttpPost]
        public async Task<IActionResult> TogglePause(int id)
        {
            _logger.LogInformation("Toggling pause status for sponsorship ID {Id}.", id);
            await _sponsorshipService.TogglePauseAsync(id);
            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            _logger.LogInformation("Canceling sponsorship ID {Id}.", id);
            await _sponsorshipService.CancelAsync(id);
            return RedirectToAction("List");
        }

        //public async Task<IActionResult> List(string status = "Active")
        //{
        //    var sponsorships = await _sponsorshipService.GetAllAsync();

        //    // Filter based on the status parameter
        //    var filtered = sponsorships.Where(s =>
        //        (status == "Active" && s.Status == "Active") ||
        //        (status == "Pending" && s.Status == "Paused") ||
        //        (status == "Cancelled" && s.Status == "Cancelled")
        //    ).ToList();

        //    ViewBag.CurrentStatus = status; // So view knows which one to select
        //    return View(filtered);
        //}

    }
}
