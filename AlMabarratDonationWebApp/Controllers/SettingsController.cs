using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Web.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ISponsorshipSettingsService _settingsService;
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(ISponsorshipSettingsService settingsService, ILogger<SettingsController> logger)
        {
            _settingsService = settingsService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Fetching sponsorship settings for Index view.");

                var settings = await _settingsService.GetSettingsAsync();

                if (settings == null)
                {
                    _logger.LogWarning("No sponsorship settings found. Returning default values.");

                    settings = new SponsorshipSettingsDto
                    {
                        MinimumAmount = 15,
                        YearlyFull = 5000
                    };
                }

                return View(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while loading the settings.");
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Index(SponsorshipSettingsDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid SponsorshipSettingsDto submitted. Validation failed.");
                return View(dto);
            }

            try
            {
                if (dto.Id == 0)
                {
                    _logger.LogInformation("Adding new sponsorship settings.");
                    await _settingsService.AddSettingsAsync(dto);
                }
                else
                {
                    _logger.LogInformation("Updating existing sponsorship settings. Id: {Id}", dto.Id);
                    await _settingsService.UpdateSettingsAsync(dto);
                }

                TempData["Success"] = "Settings updated successfully.";
                _logger.LogInformation("Sponsorship settings updated successfully.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while saving the settings.");
                return View("Error");
            }
        }
    }
}
