using Microsoft.AspNetCore.Mvc;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Hosting;
using System.Threading.Tasks;
using System.IO;
using Stripe.Checkout;

namespace AlMabarratDonationWebApp.Controllers
{
    public class CampaignController : Controller
    {
        private readonly ICampaignService _campaignService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CampaignController(ICampaignService campaignService, IWebHostEnvironment webHostEnvironment)
        {
            _campaignService = campaignService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var campaigns = await _campaignService.GetAllCampaignsAsync();
            return View(campaigns);
        }

        public async Task<IActionResult> IndexUI()
        {
            var campaigns = await _campaignService.GetAllCampaignsAsync();
            return View(campaigns);
        }

        public async Task<IActionResult> Details(int id)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(id);
            if (campaign == null)
                return NotFound();

            return View(campaign);
        }

        public IActionResult Create()
        {
            return View(new CampaignDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CampaignDto campaignDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                foreach (var error in errors)
                    Console.WriteLine("ModelState error: " + error);

                return View(campaignDto);
            }

            if (campaignDto.ImageFile != null && campaignDto.ImageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "campaigns");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(campaignDto.ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await campaignDto.ImageFile.CopyToAsync(stream);
                    }

                    campaignDto.MediaURLs = "/uploads/campaigns/" + fileName;
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine("Image upload failed: " + ex);

                    
                    ModelState.AddModelError(string.Empty, "Warning: Image upload failed, campaign will be created without image.");

                    campaignDto.MediaURLs = null; 
                }
            }
            else
            {
                campaignDto.MediaURLs = null;
            }

            try
            {
                await _campaignService.CreateCampaignAsync(campaignDto);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(campaignDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CreateCampaignAsync failed: " + ex);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while creating the campaign.");
                return View(campaignDto);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(id);
            if (campaign == null)
                return NotFound();

            return View(campaign);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CampaignDto campaignDto)
        {
            if (id != campaignDto.CampaignID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(campaignDto);

            if (campaignDto.ImageFile != null && campaignDto.ImageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "campaigns");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid() + Path.GetExtension(campaignDto.ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await campaignDto.ImageFile.CopyToAsync(stream);
                    }

                    campaignDto.MediaURLs = "/uploads/campaigns/" + fileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Image upload failed: " + ex.Message);
                    return View(campaignDto);
                }
            }

            await _campaignService.UpdateCampaignAsync(campaignDto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _campaignService.DeleteCampaignAsync(id);
            if (!deleted)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> CreateStripeSession([FromBody] CreateStripeSessionRequest request)
        {
            if (request == null || request.CampaignId <= 0 || request.Amount <= 0)
                return BadRequest("Invalid request.");

            var campaign = await _campaignService.GetCampaignByIdAsync(request.CampaignId);
            if (campaign == null)
                return NotFound();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "usd",
                    UnitAmount = (long)(request.Amount * 100),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = $"Donation to: {campaign.Title}"
                    }
                },
                Quantity = 1,
            }
        },
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/Campaign/Success?campaignId={request.CampaignId}&amount={request.Amount}",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/Campaign/Cancel"
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return Json(new { sessionId = session.Id });
        }



        public class CreateStripeSessionRequest
        {
            public int CampaignId { get; set; }
            public decimal Amount { get; set; }
        }

        public async Task<IActionResult> Success(int campaignId, decimal amount)
        {
            if (amount > 0)
            {
                var result = await _campaignService.AddDonationToCampaignAsync(campaignId, amount);
                if (!result)
                    return NotFound();
            }

            return Redirect("/Campaign/IndexUI");
        }
        public async Task<IActionResult> History()
        {
            var completedCampaigns = await _campaignService.GetCompletedCampaignsAsync();
            return View("History", completedCampaigns);
        }



    }
}
