using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Identity;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class SponsorshipRequestService : ISponsorshipRequestService
    {
        private readonly ISponsorshipRequestRepository _sponsorshipRequestRepository;

        private readonly ISponsorshipRequestRepository _repository;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly Microsoft.AspNetCore.Identity.UserManager<AppUser> _userManager;

        public SponsorshipRequestService(
        ISponsorshipRequestRepository sponsorshipRequestRepository,
        ISponsorshipRequestRepository repository,
        IMapper mapper,
        INotificationService notificationService,
        Microsoft.AspNetCore.Identity.UserManager<AppUser> userManager) 
        {
            _sponsorshipRequestRepository = sponsorshipRequestRepository;
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _notificationService = notificationService;
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager)); 
        }

        public async Task<SponsorshipRequestDto> GetByIdAsync(int id)
        {
            var request = await _sponsorshipRequestRepository.GetByIdAsync(id);
            return _mapper.Map<SponsorshipRequestDto>(request);
        }

        public async Task CreateSponsorshipRequestAsync(CreateSponsorshipRequestDto dto, string userId)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrEmpty(userId)) throw new ArgumentException("User ID is required.", nameof(userId));

            decimal? amount = null;

            if (dto.Amount?.ToLower() == "custom")
            {
                amount = dto.CustomAmount;
            }
            else if (decimal.TryParse(dto.Amount, out var parsedAmount))
            {
                amount = parsedAmount;
            }

            if (amount is null || amount <= 0)
            {
                throw new ArgumentException("Invalid amount provided.");
            }

            // --- NEW LOGIC: Auto-set PaymentType for standard amounts ---
            if (dto.Amount != null && !dto.Amount.Equals("custom", StringComparison.OrdinalIgnoreCase))
            {
                switch (dto.Amount.Trim())
                {
                    case "$500.00 (Monthly)":
                        dto.PaymentType = "Monthly";
                        break;
                    case "$2,000.00 (Seasonal)":
                        dto.PaymentType = "Seasonal";
                        break;
                    case "$3,000.00 (Half-Year)":
                        dto.PaymentType = "Half Year";
                        break;
                    case "$6,000.00 (Yearly Full)":
                        dto.PaymentType = "Yearly";
                        break;
                }
            }
            // -----------------------------------------------------------

            var sponsorshipRequest = new SponsorshipRequest
            {
                AgeGroup = dto.AgeGroup,
                Gender = dto.Gender,
                Amount = amount,
                PaymentType = dto.PaymentType,
                SponsorshipType = dto.SponsorshipType,
                AppUserId = userId,
                RequestedOn = DateTime.UtcNow,
                IsHandled = false,
                Description = dto.Description,
            };

            // Get the sender's email
            var user = await _userManager.FindByIdAsync(userId);
            var senderEmail = user?.Email ?? "Unknown";
            // on each request sending a notification is sent 
            var notificationDto = new NotificationDto
            {
                Title = "New Sponsorship Request",
                Message = $"A new sponsorship request was submitted by {senderEmail}.",
                NotificationTypeId = 1, // SponsorshipRequestReceived Type
                TargetUrl = "/Admin/SponsorshipRequests",
                Severity = "Info",
                SenderUserId = userId
            };

            await _notificationService.SendToRolesAsync(notificationDto, "Admin", "Staff");
            await _repository.AddAsync(sponsorshipRequest);
        }




        public async Task<List<SponsorshipRequestDto>> GetAllAsync()
        {
            var sponsorshipRequests = await _repository.GetAllWithDonorAsync();

            var sponsorshipRequestDtos = sponsorshipRequests.Select(sr => new SponsorshipRequestDto
            {
                SponsorshipRequestId = sr.Id,
                AgeGroup = sr.AgeGroup,
                Gender = sr.Gender,
                Amount = sr.Amount?.ToString("F2"), 
                PaymentType = sr.PaymentType,
                SponsorshipType = sr.SponsorshipType,
                DonorEmail = sr.AppUser.Email,
                DonorName = sr.AppUser.FullName,
                Description = sr.Description,
                IsHandled = sr.IsHandled,


            }).ToList();


            return sponsorshipRequestDtos;
        }

        public async Task<List<SponsorshipRequestDto>> GetUnhandledAsync()
        {
            var requests = await _repository.GetUnhandledRequestsWithDonorAsync();

            return requests.Select(sr => new SponsorshipRequestDto
            {
                SponsorshipRequestId = sr.Id,
                AgeGroup = sr.AgeGroup,
                Gender = sr.Gender,
                Amount = sr.Amount?.ToString("F2"),
                PaymentType = sr.PaymentType,
                SponsorshipType = sr.SponsorshipType,
                DonorEmail = sr.AppUser.Email,
                DonorName = sr.AppUser.FullName,
                Description = sr.Description,
                IsHandled = sr.IsHandled,


            }).ToList();
        }


        public async Task MarkAsHandledAsync(int requestId)
        {
            var request = await _repository.GetByIdAsync(requestId);
            if (request != null)
            {
                request.IsHandled = true;
                await _repository.UpdateAsync(request);
            }
        }

        public Task<List<SponsorshipRequestDto>> GetAllWithDonorEmailAsync()
        {
            throw new NotImplementedException();
        }

        //counts unhandled requests
        public async Task<int> GetPendingRequestsCountAsync(DateTime? month = null)
        {
            var allRequests = await _sponsorshipRequestRepository.GetAllAsync();
            var filtered = allRequests.Where(r => !r.IsHandled);

            if (month.HasValue)
            {
                var start = new DateTime(month.Value.Year, month.Value.Month, 1);
                var end = start.AddMonths(1);
                filtered = filtered.Where(r => r.RequestedOn >= start && r.RequestedOn < end);
            }

            return filtered.Count();
        }



        public async Task<List<SponsorshipRequestDto>> GetRecentPendingRequestsAsync(int count = 3)
        {
            var requests = await _sponsorshipRequestRepository.GetRecentPendingRequestsAsync(count);

            // Map to DTO (manual mapping)
            return requests.Select(r => new SponsorshipRequestDto
            {
                SponsorshipRequestId = r.Id,
                DonorEmail = r.AppUser?.Email,
                DonorName = r.AppUser?.FullName, // Only if you have FullName in your AppUser
                Gender = r.Gender,
                AgeGroup = r.AgeGroup,
                RequestedOn = r.RequestedOn,
                // Add other fields as needed
            }).ToList();
        }


    }
}