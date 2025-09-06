using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Application.Services;
using AlMabarratDonationWebApp.Application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.Net;
using System.Security.Claims;

namespace AlMabarratDonationWebApp.Web.Controllers
{
    [Authorize]
    public class OrphanController : Controller
    {
        private readonly IOrphanService _orphanService;
        private readonly ISponsorshipRequestService _sponsorshipRequestService;
        private readonly IDonorService _donorService;


        public OrphanController(
                 ISponsorshipRequestService sponsorshipRequestService,
                 IDonorService donorService,
                 IOrphanService orphanService)
        {
            _sponsorshipRequestService = sponsorshipRequestService;
            _donorService = donorService;
            _orphanService = orphanService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orphans = await _orphanService.GetAllAsync();
            ViewBag.Nationalities = await _orphanService.GetAllNationalityNamesAsync();
            return View("Index", orphans);
        }

        //public async Task<IActionResult> FetchOrphansForSponsorship(int sponsorshipRequestId, int donorId)
        //{
        //    var request = await _sponsorshipRequestService.GetByIdAsync(sponsorshipRequestId);
        //    if (request == null)
        //        return NotFound("Request not found");

        //    var donor = await _donorService.GetByAppUserIdAsync(request.AppUserId);
        //    if (donor == null)
        //        return NotFound("Donor not found");

        //    ViewBag.SponsorshipRequestId = request.SponsorshipRequestId;
        //    ViewBag.DonorID = donorId;

        //    Debug.WriteLine($"AgeGroup from request: {request.AgeGroup}");

        //    var filteredOrphans = await _orphanService.GetFilteredOrphansAsync(request);

        //    return View("~/Views/Sponsorship/SelectOrphans.cshtml", filteredOrphans);
        //}
        public async Task<IActionResult> FetchOrphansForSponsorship(int sponsorshipRequestId)
        {
            var request = await _sponsorshipRequestService.GetByIdAsync(sponsorshipRequestId);
            if (request == null)
                return NotFound("Request not found");

            var donor = await _donorService.GetByAppUserIdAsync(request.AppUserId);
            if (donor == null)
                return NotFound("Donor not found");

            ViewBag.SponsorshipRequestId = sponsorshipRequestId;
            ViewBag.DonorID = donor.Id;

            Debug.WriteLine($"AgeGroup from request: {request.AgeGroup}");

            var filteredOrphans = await _orphanService.GetFilteredOrphansAsync(request);

            return View("~/Views/Sponsorship/SelectOrphans.cshtml", filteredOrphans);
        }



        private bool IsAgeInGroup(int age, string? ageGroup)
        {
            if (string.IsNullOrWhiteSpace(ageGroup) || ageGroup.Equals("Any", StringComparison.OrdinalIgnoreCase))
                return true;

            ageGroup = ageGroup.Trim().Replace(" ", ""); // clean spacing

            if (ageGroup.Contains('-'))
            {
                var parts = ageGroup.Split('-');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int start) &&
                    int.TryParse(parts[1], out int end))
                {
                    return age >= start && age <= end;
                }
            }

            if (ageGroup.EndsWith("+"))
            {
                var numPart = ageGroup.Substring(0, ageGroup.Length - 1);
                if (int.TryParse(numPart, out int minAge))
                {
                    return age >= minAge;
                }
            }

            return false;
        }
        public async Task<IActionResult> Create()
        {
            var nationalities = await _orphanService.GetAllNationalityNamesAsync();
            var viewModel = new CreateOrphanViewModel
            {
                Nationalities = nationalities.Select(n => new SelectListItem
                {
                    Text = n,
                    Value = n
                })
            };
            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrphanViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var nationalities = await _orphanService.GetAllNationalityNamesAsync();
                viewModel.Nationalities = nationalities.Select(n => new SelectListItem
                {
                    Text = n,
                    Value = n,
                    Selected = (n == viewModel.Nationality)
                });
                return View(viewModel);
            }

            var dto = new CreateOrphanDto
            {
                FullName = viewModel.FullName,
                DateOfBirth = viewModel.DateOfBirth,
                Gender = viewModel.Gender,
                Age = viewModel.Age,
                LostParents = viewModel.LostParents,
                Status = viewModel.Status,
                DateJoined = viewModel.DateJoined,
                MotherName = viewModel.MotherName,
                Nationality = viewModel.Nationality,
                HealthCondition = viewModel.HealthCondition
            };

            await _orphanService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var orphan = await _orphanService.GetByIdAsync(id);
            if (orphan == null) return NotFound();

            var nationalities = await _orphanService.GetAllNationalityNamesAsync();

            var viewModel = new CreateOrphanViewModel
            {
                OrphanID = orphan.OrphanID,
                FullName = orphan.FullName,
                DateOfBirth = orphan.DateOfBirth,
                Gender = orphan.Gender,
                Age = orphan.Age,
                LostParents = orphan.LostParents,
                Status = orphan.Status,
                DateJoined = orphan.DateJoined,
                MotherName = orphan.MotherName,
                Nationality = orphan.Nationality,
                HealthCondition = orphan.HealthCondition,
                Nationalities = nationalities.Select(n => new SelectListItem
                {
                    Text = n,
                    Value = n,
                    Selected = (n == orphan.Nationality)
                })
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CreateOrphanViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var nationalityNames = await _orphanService.GetAllNationalityNamesAsync();
                viewModel.Nationalities = nationalityNames.Select(n => new SelectListItem
                {
                    Text = n,
                    Value = n,
                    Selected = (n == viewModel.Nationality)
                });
                return View(viewModel);
            }

            var dto = new UpdateOrphanDto
            {
                OrphanID = viewModel.OrphanID,
                FullName = viewModel.FullName,
                DateOfBirth = viewModel.DateOfBirth,
                Gender = viewModel.Gender,
                Age = viewModel.Age,
                LostParents = viewModel.LostParents,
                Status = viewModel.Status,
                DateJoined = viewModel.DateJoined,
                MotherName = viewModel.MotherName,
                Nationality = viewModel.Nationality,
                HealthCondition = viewModel.HealthCondition
            };

            var updated = await _orphanService.UpdateAsync(dto);
            if (updated == null) return NotFound();

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _orphanService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return RedirectToAction(nameof(Index)); 
        }

        public async Task<IActionResult> Details(int id)
        {
            var orphan = await _orphanService.GetByIdAsync(id);
            if (orphan == null) return NotFound();

            return View(orphan);
        }
    }
}
