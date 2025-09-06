using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Controllers
{
    [Authorize]
    public class SponsorshipRequestController : Controller
    {
        private readonly ISponsorshipRequestService _sponsorshipRequestService;
        private readonly IOrphanService _orphanService;
        private readonly IDonorService _donorService;
        private readonly ISponsorshipService _sponsorshipService;
        private readonly ISponsorshipSettingsService _settingsService;
        private readonly INotificationService _notificationService;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<SponsorshipRequestController> _logger;

        public SponsorshipRequestController(
            ISponsorshipRequestService sponsorshipRequestService,
            IOrphanService orphanService,
            ISponsorshipSettingsService settingsService,
            ISponsorshipService sponsorshipService,
            IDonorService donorService,
            INotificationService notificationService,
            IEmailSender emailSender,
            ILogger<SponsorshipRequestController> logger)
        {
            _sponsorshipRequestService = sponsorshipRequestService ?? throw new ArgumentNullException(nameof(sponsorshipRequestService));
            _orphanService = orphanService ?? throw new ArgumentNullException(nameof(orphanService));
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
            _sponsorshipService = sponsorshipService ?? throw new ArgumentNullException(nameof(sponsorshipService));
            _donorService = donorService ?? throw new ArgumentNullException(nameof(donorService));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        public async Task<IActionResult> Index(string status = "unhandled")
        {
            List<SponsorshipRequestDto> sponsorshipRequests;

            if (User.IsInRole("Admin"))
            {
                // Admin: filter by dropdown (default "unhandled")
                switch ((status ?? "unhandled").ToLower())
                {
                    case "handled":
                        sponsorshipRequests = (await _sponsorshipRequestService.GetAllAsync())
                            .Where(r => r.IsHandled).ToList();
                        break;
                    case "all":
                        sponsorshipRequests = await _sponsorshipRequestService.GetAllAsync();
                        break;
                    default: // unhandled
                        sponsorshipRequests = (await _sponsorshipRequestService.GetAllAsync())
                            .Where(r => !r.IsHandled).ToList();
                        break;
                }
            }
            else if (User.IsInRole("Staff"))
            {
                // Staff: only unhandled, no dropdown needed
                sponsorshipRequests = await _sponsorshipRequestService.GetUnhandledAsync();
            }
            else
            {
                sponsorshipRequests = new List<SponsorshipRequestDto>();
                ViewBag.ErrorMessage = "You are not authorized to view sponsorship requests.";
            }

            var settings = await _settingsService.GetSettingsAsync();
            ViewBag.SponsorshipSettings = settings;
            ViewBag.CurrentStatus = status;
            return View("Index", sponsorshipRequests);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CreateSponsorshipRequestDto dto)
        {
            _logger.LogInformation("Received sponsorship request submission from user.");

            decimal amountToUse = 0;

            if (dto.Amount?.ToLower() == "custom")
            {
                if (!dto.CustomAmount.HasValue || dto.CustomAmount <= 0)
                {
                    _logger.LogWarning("Invalid custom amount submitted: {CustomAmount}", dto.CustomAmount);
                    ModelState.AddModelError("CustomAmount", "Please enter a valid custom amount greater than zero.");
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
                    _logger.LogWarning("Invalid amount submitted: {Amount}", dto.Amount);
                    ModelState.AddModelError("Amount", "Please select a valid amount or enter a valid custom amount.");
                }
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Sponsorship request model validation failed.");
                var settings = await _settingsService.GetSettingsAsync();
                ViewBag.SponsorshipSettings = settings;
                return View(dto);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                _logger.LogWarning("Unauthorized sponsorship request attempt - user not logged in.");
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
                var settings = await _settingsService.GetSettingsAsync();
                ViewBag.SponsorshipSettings = settings;
                return View(dto);
            }

            // Create and send notification to all admins
            var notificationDto = new NotificationDto
            {
                Title = "New Sponsorship Request",
                Message = $"A new sponsorship request has been submitted by user ID: {userId}.",
                NotificationTypeId = 1, // Replace with your actual notification type ID
                SenderUserId = userId,
                TargetUrl = "/SponsorshipRequest/IndexForAdmin",
                Severity = "Info",
                Role = null
            };

            try
            {
                await _notificationService.SendToRolesAsync(notificationDto, "Admin");
                _logger.LogInformation("Notification sent to Admin roles about new sponsorship request by user {UserId}.", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send notification to Admin roles for sponsorship request by user {UserId}.", userId);
            }

            TempData["Success"] = "Your sponsorship request has been submitted.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AssignOrphans([FromForm] List<int> orphanIds, [FromForm] int sponsorshipRequestId, [FromForm] int donorId)
        {
            _logger.LogInformation("AssignOrphans called with SponsorshipRequestId={RequestId}, DonorId={DonorId}, OrphanIds count={Count}.",
                sponsorshipRequestId, donorId, orphanIds?.Count ?? 0);

            try
            {
                if (orphanIds == null || !orphanIds.Any())
                {
                    _logger.LogWarning("No orphans selected in AssignOrphans.");
                    return BadRequest("❌ No orphan selected.");
                }

                int selectedOrphanId = orphanIds.First();

                var request = await _sponsorshipRequestService.GetByIdAsync(sponsorshipRequestId);
                if (request == null)
                {
                    _logger.LogWarning("Sponsorship request not found with ID {RequestId}.", sponsorshipRequestId);
                    return BadRequest("❌ Sponsorship request not found.");
                }

                var donor = await _donorService.GetByAppUserIdAsync(request.AppUserId);
                if (donor == null || string.IsNullOrWhiteSpace(donor.Email))
                {
                    _logger.LogWarning("Donor not found or missing email for AppUserId {AppUserId}.", request.AppUserId);
                    return BadRequest("❌ Donor not found or email is missing.");
                }

                var orphan = await _orphanService.GetByIdAsync(selectedOrphanId);
                if (orphan == null)
                {
                    _logger.LogWarning("Orphan not found with ID {OrphanId}.", selectedOrphanId);
                    return BadRequest("❌ Orphan not found.");
                }

                var dto = new SponsorshipDto
                {
                    DonorID = donor.Id,
                    OrphanID = selectedOrphanId,
                    Id = request.SponsorshipRequestId,
                    Amount = decimal.TryParse(request.Amount, out var amount) ? amount : 0m,
                    SponsorshipType = request.SponsorshipType,
                    PaymentType = request.PaymentType,
                    DateAssigned = DateTime.Now,
                    Status = "Active"
                };

                await _sponsorshipService.AssignOrphanAsync(dto);
                await _orphanService.UpdateSponsorshipStatusAsync(selectedOrphanId, "Sponsored");
                await _sponsorshipRequestService.MarkAsHandledAsync(sponsorshipRequestId);

                _logger.LogInformation("Assigned orphan ID {OrphanId} to donor ID {DonorId} for sponsorship request ID {RequestId}.",
                    selectedOrphanId, donor.Id, sponsorshipRequestId);

                // Calculate orphan age
                int age = DateTime.Now.Year - orphan.DateOfBirth.Year;
                if (DateTime.Now < orphan.DateOfBirth.AddYears(age))
                    age--;

                var donorEmail = donor.Email;
                if (string.IsNullOrWhiteSpace(donorEmail))
                {
                    _logger.LogWarning("Donor email missing when sending confirmation email for donor ID {DonorId}.", donor.Id);
                    return BadRequest("❌ Donor email not found. Make sure AppUser is included.");
                }

                var emailBody = $@"
                    Dear {donor.AppUserName},<br><br>
                    We are pleased to inform you that your sponsorship request has been approved.<br><br>
                    <strong>Orphan Details:</strong><br>
                    • Name: {orphan.FullName}<br>
                    • Age: {age} years old<br>
                    • Health Condition: {orphan.HealthCondition}<br>
                    • Lost Parents: {orphan.LostParents}<br><br>
                    Thank you for your generous support and for being part of our mission to care for orphans.<br><br>
                    Best regards,<br>
                    <em>Al-Mabarrat Association Team</em>";

                await _emailSender.SendEmailAsync(donorEmail, "Sponsorship Confirmation", emailBody);
                _logger.LogInformation("Sponsorship confirmation email sent to donor {DonorEmail}.", donorEmail);

                return Ok("✅ Orphan assigned and email sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during AssignOrphans for SponsorshipRequestId={RequestId}, DonorId={DonorId}.",
                    sponsorshipRequestId, donorId);
                return BadRequest("❌ Error: " + ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> SelectOrphans(int sponsorshipRequestId, int donorId)
        {
            _logger.LogInformation("SelectOrphans called with SponsorshipRequestId={RequestId}, DonorId={DonorId}.",
                sponsorshipRequestId, donorId);

            var request = await _sponsorshipRequestService.GetByIdAsync(sponsorshipRequestId);
            if (request == null)
            {
                _logger.LogWarning("Sponsorship request not found with ID {RequestId}.", sponsorshipRequestId);
                return NotFound();
            }

            var donor = await _donorService.GetByAppUserIdAsync(request.AppUserId);
            if (donor == null)
            {
                _logger.LogWarning("Donor not found with AppUserId {AppUserId}.", request.AppUserId);
                return NotFound();
            }

            _logger.LogInformation("Redirecting to FetchOrphansForSponsorship with SponsorshipRequestId={RequestId}, DonorId={DonorId}.",
                sponsorshipRequestId, donor.Id);

            return RedirectToAction("FetchOrphansForSponsorship", "Orphan", new
            {
                sponsorshipRequestId = sponsorshipRequestId,
                donorId = donor.Id
            });
        }
    }
}

