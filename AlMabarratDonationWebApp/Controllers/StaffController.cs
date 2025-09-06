using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Services;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Web.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<StaffController> _logger;
        private readonly ISponsorshipService _sponsorshipService;
        private readonly ISponsorshipRequestService _sponsorshipRequestService;

        public StaffController(
            IStaffService staffService,
            IMapper mapper,
            UserManager<AppUser> userManager,
            ILogger<StaffController> logger,
            ISponsorshipService sponsorshipService,
            ISponsorshipRequestService sponsorshipRequestService)
        {
            _staffService = staffService;
            _mapper = mapper;
            _userManager = userManager;
            _logger = logger;
            _sponsorshipService = sponsorshipService;
            _sponsorshipRequestService = sponsorshipRequestService;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Loading staff list for Index view.");
            var staffList = await _staffService.GetAllStaffWithUsersAsync();
            _logger.LogInformation("Retrieved {Count} staff members.", staffList?.Count() ?? 0);
            return View(staffList);
        }

        public IActionResult Create()
        {
            _logger.LogInformation("Navigated to Create staff form.");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffDto dto)
        {
            _logger.LogInformation("Received request to create staff with email: {Email}", dto.Email);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create staff model state invalid.");
                return View(dto);
            }

            var existingUserByEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUserByEmail != null)
            {
                _logger.LogWarning("Attempt to create staff with duplicate email: {Email}", dto.Email);
                ModelState.AddModelError("Email", "The email address is already in use.");
                return View(dto);
            }

            var users = _userManager.Users.ToList();
            var existingUserByPhone = users.FirstOrDefault(u => u.PhoneNumber == dto.PhoneNumber);

            if (existingUserByPhone != null)
            {
                _logger.LogWarning("Attempt to create staff with duplicate phone number: {PhoneNumber}", dto.PhoneNumber);
                ModelState.AddModelError("PhoneNumber", "The phone number is already in use.");
                return View(dto);
            }

            var result = await _staffService.CreateStaffAsync(dto);
            if (!result)
            {
                _logger.LogError("Failed to create staff member with email: {Email}", dto.Email);
                ModelState.AddModelError("", "Failed to create staff member.");
                return View(dto);
            }

            _logger.LogInformation("Successfully created staff member with email: {Email}", dto.Email);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            _logger.LogInformation("Loading staff member with ID {Id} for editing.", id);

            var staff = await _staffService.GetStaffByIdAsync(id);
            if (staff == null)
            {
                _logger.LogWarning("Staff member with ID {Id} not found.", id);
                return NotFound();
            }

            var dto = _mapper.Map<UpdateStaffDto>(staff);

            _logger.LogInformation("Loaded staff member with ID {Id} for editing.", id);

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateStaffDto dto)
        {
            _logger.LogInformation("Received update request for staff ID {Id}.", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Edit staff model state invalid for ID {Id}.", id);
                return View(dto);
            }

            var result = await _staffService.UpdateStaffAsync(id, dto);
            if (!result)
            {
                _logger.LogError("Failed to update staff member with ID {Id}.", id);
                ModelState.AddModelError("", "Failed to update staff.");
                return View(dto);
            }

            _logger.LogInformation("Successfully updated staff member with ID {Id}.", id);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Received delete request for staff ID {Id}.", id);

            await _staffService.DeleteStaffAsync(id);

            _logger.LogInformation("Deleted staff member with ID {Id}.", id);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Dashboard()
        {
            //counts
            ViewBag.ActiveSponsorships = await _sponsorshipService.GetActiveSponsorshipsCountAsync();
            ViewBag.OrphansSupported = await _sponsorshipService.GetOrphansSupportedCountAsync();
            ViewBag.PendingRequests = await _sponsorshipRequestService.GetPendingRequestsCountAsync();
            ViewBag.ActiveDonors = await _sponsorshipService.GetActiveDonorsCountAsync();

            // Pass pending requests to the view (last 5)
            var pendingRequestsList = await _sponsorshipRequestService.GetRecentPendingRequestsAsync(5);
            ViewBag.PendingRequestsList = pendingRequestsList;

            //for the middle part
            var recentAssignments = await _sponsorshipService.GetRecentAssignmentsAsync(3);
            ViewBag.RecentAssignments = recentAssignments;

            return View();
        }
        public async Task<IActionResult> Inactive()
        {
            var inactiveStaff = await _staffService.GetInactiveStaffAsync();
            return View(inactiveStaff); // Pass the list to the view
        }





    }
}
