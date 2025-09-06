using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlMabarratDonationWebApp.ApiControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SponsorshipApiController : ControllerBase
    {
        private readonly ISponsorshipService _sponsorshipService;
        private readonly ISponsorshipRequestService _sponsorshipRequestService;
        private readonly ISponsorshipSettingsService _sponsorshipSettingsService;

        public SponsorshipApiController(
            ISponsorshipRequestService sponsorshipRequestService,
            ISponsorshipSettingsService settingsService,
            ISponsorshipService sponsorshipService)
        {
            _sponsorshipRequestService = sponsorshipRequestService;
            _sponsorshipSettingsService = settingsService;
            _sponsorshipService = sponsorshipService;
        }

        // GET: api/sponsorship/settings
        [HttpGet("settings")]
        public async Task<IActionResult> GetSettings()
        {
            var settings = await _sponsorshipSettingsService.GetSettingsAsync();
            return Ok(settings);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetAllSponsorships()
        {
            var sponsorships = await _sponsorshipService.GetAllAsync();

            var sponsorshipDtos = sponsorships.Select(s => new SponsorshipDto
            {
                SponsorshipID = s.SponsorshipID,
                DonorID = s.DonorID,
                OrphanID = s.OrphanID,
                Amount = s.Amount,
                DateAssigned = s.DateAssigned,
                SponsorshipType = s.SponsorshipType,
                PaymentType = s.PaymentType,
                Status = s.Status,
                IsPaused = s.IsPaused,
                IsDeleted = s.IsDeleted,
                DonorName = s.Donor?.AppUser?.FullName ?? string.Empty,
                OrphanName = s.Orphan?.FullName ?? string.Empty
            }).ToList();

            return Ok(sponsorshipDtos);
        }



        [HttpPost("request")]
        public async Task<IActionResult> CreateSponsorshipRequest([FromBody] CreateSponsorshipRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request data.");

            decimal amountToUse = 0;

            if (dto.Amount?.ToLower() == "custom")
            {
                if (!dto.CustomAmount.HasValue || dto.CustomAmount <= 0)
                    return BadRequest("Custom amount must be greater than zero.");
                amountToUse = dto.CustomAmount.Value;
            }
            else if (!decimal.TryParse(dto.Amount, out amountToUse) || amountToUse <= 0)
            {
                return BadRequest("Amount must be a valid number greater than zero.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("User must be logged in to submit a request.");

            dto.RequestedOn = DateTime.Now;
            dto.IsHandled = false;
            dto.Amount = amountToUse.ToString();

            await _sponsorshipRequestService.CreateSponsorshipRequestAsync(dto, userId);
            return Ok("Sponsorship request submitted.");
        }

        [HttpPost("toggle/{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> TogglePause(int id)
        {
            await _sponsorshipService.TogglePauseAsync(id);
            return Ok("Sponsorship pause status toggled.");
        }

        // POST: api/sponsorship/cancel/5
        [HttpPost("cancel/{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _sponsorshipService.CancelAsync(id);
            return Ok("Sponsorship cancelled.");
        }
    }
}
