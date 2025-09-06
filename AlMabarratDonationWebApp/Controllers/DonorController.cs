using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AlMabarratDonationWebApp.UI.Controllers
{
    public class DonorController : Controller
    {
        private readonly IDonorService _donorService;

        public DonorController(IDonorService donorService)
        {
            _donorService = donorService;
        }

    
        public async Task<IActionResult> Index()
        {
            var donors = await _donorService.GetAllDonorsAsync();
            return View(donors);
        }

       
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDonorDto dto)
        {
            if (ModelState.IsValid)
            {
                await _donorService.AddDonorAsync(dto);
                return RedirectToAction(nameof(Index)); 
            }

            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var donor = await _donorService.GetDonorForUpdateAsync(id);
            if (donor == null)
                return NotFound();

            return View(donor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateDonorDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _donorService.UpdateDonorAsync(id, dto);
                return RedirectToAction(nameof(Index)); 
            }

            return View(dto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var donor = await _donorService.GetDonorByIdAsync(id);
            if (donor == null)
                return NotFound();

            return View(donor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _donorService.DeleteDonorAsync(id, "User requested deletion");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to delete donor. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
