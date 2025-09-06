using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Application.Services;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity; 

namespace AlMabarratDonationWebApp.Pages.DonorDashboard
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ISponsorshipPaymentService _paymentService;
        private readonly IDonorRepository _donorRepository;
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IDonationTypeService _donationTypeService;
        private readonly UserManager<AppUser> _userManager;


        public IndexModel(
            AppDbContext context,
            ISponsorshipPaymentService paymentService,
            IDonorRepository donorRepository,
            IConfiguration configuration,
            IDonationTypeService donationTypeService,
                    UserManager<AppUser> userManager) 

        {
            _context = context;
            _paymentService = paymentService;
            _donorRepository = donorRepository;
            _configuration = configuration;
            _userManager = userManager; // assign here

            _donationTypeService = donationTypeService;

            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }
        public string UserEmail { get; set; }
        public List<DonationTypeDto> DonationTypes { get; set; }

        public List<SponsorshipPaymentDto> UpcomingPayments { get; set; } = new();
        public List<SponsorshipPaymentDto> RecentPayments { get; set; } = new();
        public List<GeneralDonation> PaidDonations { get; set; } = new();
        public decimal TotalPaidDonations { get; set; }


        [TempData]
        public string PaymentStatusMessage { get; set; }

        public async Task OnGetAsync(DateTime? startDate, DateTime? endDate)
        {
            DonationTypes = await _donationTypeService.GetAllAsync();

            // Handle Stripe payment callback
            if (Request.Query.ContainsKey("payment_success") && Request.Query.ContainsKey("paymentId"))
            {
                if (bool.TryParse(Request.Query["payment_success"], out var success) && success)
                {
                    if (int.TryParse(Request.Query["paymentId"], out var paymentId))
                    {
                        await ProcessSuccessfulPayment(paymentId);
                        PaymentStatusMessage = "Payment processed successfully!";
                    }
                }
            }

            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var donor = await _donorRepository.GetByAppUserIdAsync(appUserId);
            UserEmail = User.Identity?.Name;

            if (donor != null)
            {
                // Default to showing next 3 months if no dates specified
                var defaultStart = DateTime.Today;
                var defaultEnd = DateTime.Today.AddMonths(3);

                UpcomingPayments = await _paymentService.GetUpcomingPaymentsAsync(
                    donor.Id,
                    startDate ?? defaultStart,
                    endDate ?? defaultEnd
                );

                RecentPayments = await _paymentService.GetRecentPaymentsAsync(donor.Id);
                PaidDonations = await _context.GeneralDonations
        .Include(d => d.DonationType)
        .Where(d => d.DonorId == donor.Id && d.Status == "Pending")
        .OrderByDescending(d => d.CreatedAt)
        .ToListAsync();

                TotalPaidDonations = PaidDonations.Sum(d => d.Amount);
            }
        }

        public async Task<IActionResult> OnPostPostponePaymentAsync(int paymentId)
        {
            try
            {
                var success = await _paymentService.PostponeAsync(paymentId);
                if (!success)
                    return BadRequest(new { error = "Payment could not be postponed" });

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostReinstatePaymentAsync(int paymentId)
        {
            var payment = await _context.SponsorshipPayments.FindAsync(paymentId);
            if (payment == null || payment.Status != "Postponed")
                return BadRequest(new { error = "Invalid payment status or payment not found" });

            payment.Status = "Pending";
            await _context.SaveChangesAsync();
            return new JsonResult(new { success = true });
        }

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> OnPostCreateGeneralDonationCheckoutAsync(string donationType, decimal amount)
        {
            var userId = _userManager.GetUserId(User);

            // Get DonationTypeId from the donationType name
            var donationTypeEntity = await _context.DonationTypes
                .FirstOrDefaultAsync(dt => dt.Name == donationType);

            if (donationTypeEntity == null)
            {
                return BadRequest("Invalid donation type.");
            }

            // Step 1: Create Stripe session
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
                    UnitAmount = (long)(amount * 100), // Stripe expects cents
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = $"Donation - {donationType}"
                    }
                },
                Quantity = 1
            }
        },
                Mode = "payment",
                SuccessUrl = Url.Page("/Success", null, new { area = "" }, Request.Scheme),
                CancelUrl = Url.Page("/DonorDashboard", null, new { area = "" }, Request.Scheme),
                Metadata = new Dictionary<string, string>
        {
            { "AppUserId", userId },
            { "DonationType", donationType }
        }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var donor = await _donorRepository.GetByAppUserIdAsync(appUserId);
            if (donor == null)
            {
                return BadRequest("Donor not found.");
            }

            var donation = new GeneralDonation
            {
                DonorId = donor.Id,  // <-- use int donor.Id here
                DonationTypeId = donationTypeEntity.Id,
                Amount = amount,
                CreatedAt = DateTime.UtcNow,
                StripeSessionId = session.Id,
                Status = "Pending"
            };


            _context.GeneralDonations.Add(donation);
            await _context.SaveChangesAsync();

            return new JsonResult(new { id = session.Id });
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostCreateStripeCheckout(int paymentId)
        {
            try
            {
                var payment = await _context.SponsorshipPayments
                    .Include(p => p.Sponsorship)
                    .FirstOrDefaultAsync(p => p.Id == paymentId);

                if (payment == null)
                {
                    return BadRequest(new { error = "Payment not found" });
                }

                if (payment.Status != "Pending" && payment.Status != "Postponed")
                {
                    return BadRequest(new { error = "Payment is not in a payable state" });
                }

                var domain = _configuration["AppSettings:BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new()
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmount = (long)(payment.Amount * 100),
                                Currency = "usd",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"Sponsorship #{payment.SponsorshipId}",
                                    Description = $"Payment due {payment.DueDate:d}"
                                }
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    SuccessUrl = $"{domain}/DonorDashboard?payment_success=true&paymentId={paymentId}",
                    CancelUrl = $"{domain}/DonorDashboard?payment_cancelled=true",
                    Metadata = new Dictionary<string, string>
                    {
                        { "payment_id", paymentId.ToString() }
                    }
                };

                var service = new SessionService();
                var session = await service.CreateAsync(options);

                // Update payment status to indicate it's being processed
                payment.Status = "Processing";
                await _context.SaveChangesAsync();

                return new JsonResult(new { id = session.Id });
            }
            catch (StripeException ex)
            {
                return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private async Task ProcessSuccessfulPayment(int paymentId)
        {
            var payment = await _context.SponsorshipPayments
                .Include(p => p.Sponsorship) // To access PaymentType
                .FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment != null)
            {
                payment.Status = "Paid";
                payment.PaidDate = DateTime.UtcNow;

                var sponsorship = payment.Sponsorship;

                if (sponsorship != null && !string.IsNullOrEmpty(sponsorship.PaymentType))
                {
                    // Calculate next due date based on payment type
                    DateTime nextDueDate = payment.PaidDate.Value;
                    string type = sponsorship.PaymentType.Trim().ToLower();

                    switch (type)
                    {
                        case "monthly":
                            nextDueDate = nextDueDate.AddMonths(1);
                            break;

                        case "seasonly":
                        case "seasonal":
                            nextDueDate = nextDueDate.AddMonths(3);
                            break;

                        case "half year":
                        case "half-year":
                        case "halfyear":
                            nextDueDate = nextDueDate.AddMonths(6);
                            break;

                        case "yearly":
                        case "annual":
                            nextDueDate = nextDueDate.AddYears(1);
                            break;

                        default:
                            // Optional: Handle unknown types
                            return;
                    }

                    // Create a new SponsorshipPayment for the next cycle
                    var newPayment = new SponsorshipPayment
                    {
                        SponsorshipId = sponsorship.SponsorshipID,
                        DueDate = nextDueDate,
                        Amount = payment.Amount, 
                        Status = "Pending"
                    };

                    await _context.SponsorshipPayments.AddAsync(newPayment);
                }

                await _context.SaveChangesAsync();
            }
        }



    }
}