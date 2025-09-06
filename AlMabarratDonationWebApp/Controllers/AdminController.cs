using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Services;
using AlMabarratDonationWebApp.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlMabarratDonationWebApp.Controllers
{
    [Authorize(Roles ="Admin")]


    public class AdminController : Controller
    {
        private readonly ISponsorshipService _sponsorshipService;
        private readonly IStaffService _staffService;
        private readonly IOrphanService _orphanService;

        private readonly ICampaignService _campaignService;

        public AdminController(
            IOrphanService orphanService,
            IStaffService staffService,
            ISponsorshipService sponsorshipService,
            ICampaignService campaignService) 
        {
            _sponsorshipService = sponsorshipService;
            _staffService = staffService;
            _orphanService = orphanService;
            _campaignService = campaignService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var InactiveStaff = await _staffService.GetInactiveStaffAsync();
            ViewBag.InActiveStaffCount = InactiveStaff.Count;
            ViewBag.ActiveDonors = await _sponsorshipService.GetActiveDonorsCountAsync();
            ViewBag.TotalOrphans = await _orphanService.GetTotalOrphansCountAsync();
            ViewBag.OrphansSupported = await _sponsorshipService.GetOrphansSupportedCountAsync();
            ViewBag.RecentCampaign = await _campaignService.GetLastCampaignAsync();
            ViewBag.TopCampaign = await _campaignService.GetTopRaisedCampaignAsync();

            return View();
        }

        public async Task<IActionResult> InactiveStaffList()
        {
            var inactiveStaff = await _staffService.GetInactiveStaffAsync();
            return View(inactiveStaff);
        }


    }
}