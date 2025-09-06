using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class SponsorshipService : ISponsorshipService
    {
        private readonly ISponsorshipRepository _sponsorshipRepository;
        private readonly ISponsorshipPaymentRepository _sponsorshipPaymentRepository;

        private readonly IMapper _mapper;

        private readonly IEmailSender _emailSender;
        private readonly IOrphanService _orphanService;
        public SponsorshipService(
            ISponsorshipRepository sponsorshipRepository,
            ISponsorshipPaymentRepository sponsorshipPaymentRepository,
            IMapper mapper,
            IOrphanService orphanService,
            IEmailSender emailSender 
        )
        {
            _sponsorshipRepository = sponsorshipRepository;
            _sponsorshipPaymentRepository = sponsorshipPaymentRepository;
            _mapper = mapper;
            _emailSender = emailSender;
            _orphanService = orphanService ?? throw new ArgumentNullException(nameof(orphanService));
        }

        public async Task<List<SponsorshipDto>> GetAllAsync()
        {
            var sponsorships = await _sponsorshipRepository.GetAllAsync();
            return _mapper.Map<List<SponsorshipDto>>(sponsorships);
        }

        public async Task CreateAsync(SponsorshipDto dto)
        {
            var sponsorship = _mapper.Map<Sponsorship>(dto);
            await _sponsorshipRepository.AddAsync(sponsorship);
        }
  
        public async Task UpdateAsync(SponsorshipDto dto)
        {
            var sponsorship = await _sponsorshipRepository.GetByIdAsync(dto.SponsorshipID);

            if (sponsorship == null)
            {
                throw new Exception("Sponsorship not found");
            }

            _mapper.Map(dto, sponsorship);
            await _sponsorshipRepository.UpdateAsync(sponsorship);
        }

        public async Task DeleteAsync(int id)
        {
            await _sponsorshipRepository.DeleteAsync(id);
        }

        public async Task AssignOrphanAsync(SponsorshipDto dto)
        {
            try
            {
                var sponsorship = _mapper.Map<Sponsorship>(dto);

                await _sponsorshipRepository.AddAsync(sponsorship);

                var payment = new SponsorshipPayment
                {
                    SponsorshipId = sponsorship.SponsorshipID,
                    DueDate = DateTime.UtcNow, 
                    PaidDate = null,
                    Amount = sponsorship.Amount.HasValue
                    ? sponsorship.Amount.Value
                    : throw new Exception("Sponsorship amount is null."),
                    Status = "Pending" 
                };

                await _sponsorshipPaymentRepository.AddAsync(payment); 
            }
            catch (Exception ex)
            {
                throw new Exception("SponsorshipService - Failed to assign orphan: " + ex.Message, ex);
            }
        }

        public async Task TogglePauseAsync(int sponsorshipId)
        {
            var sponsorship = await _sponsorshipRepository.GetByIdAsync(sponsorshipId);
            if (sponsorship != null)
            {
                sponsorship.IsPaused = !sponsorship.IsPaused;
                sponsorship.Status = sponsorship.IsPaused ? "Pending" : "Active";
                await _sponsorshipRepository.UpdateAsync(sponsorship);
            }
        }

        public async Task CancelAsync(int sponsorshipId)
        {
            var sponsorship = await _sponsorshipRepository.GetByIdAsync(sponsorshipId);
            if (sponsorship != null)
            {
                sponsorship.IsDeleted = true;
                sponsorship.Status = "Cancelled"; // Use "Cancelled" instead of "Deleted"
                await _sponsorshipRepository.UpdateAsync(sponsorship);


                //check eza ma 3endo other sposor by3mel status cancel
                var orphanId = sponsorship.OrphanID;
                var hasActiveSponsorships = await _sponsorshipRepository
                    .HasActiveSponsorshipAsync((int)orphanId);

                if (!hasActiveSponsorships)
                {
                    await _orphanService.UpdateSponsorshipStatusAsync((int)orphanId, "Not Sponsored");
                }
            }
        }

        public async Task<int> GetActiveSponsorshipsCountAsync(DateTime? month = null)
        {
            var sponsorships = await _sponsorshipRepository.GetAllAsync();

            if (month.HasValue)
            {
                // Filter by month/year, adjust to match your DB DateAssigned field
                return sponsorships
                    .Where(s => s.Status == "Active"
                             && !s.IsDeleted
                             && s.DateAssigned.HasValue
                             && s.DateAssigned.Value.Month == month.Value.Month
                             && s.DateAssigned.Value.Year == month.Value.Year)
                    .Count();
            }
            else
            {
                return sponsorships.Where(s => s.Status == "Active" && !s.IsDeleted).Count();
            }
        }


        //Count unique orphans who currently have at least one active sponsorship.
        public async Task<int> GetOrphansSupportedCountAsync(DateTime? month = null)
        {
            var all = await _sponsorshipRepository.GetAllAsync();
            var filtered = all.Where(s => s.Status == "Active" && !s.IsDeleted);

            if (month.HasValue)
            {
                var start = new DateTime(month.Value.Year, month.Value.Month, 1);
                var end = start.AddMonths(1);
                filtered = filtered.Where(s => s.DateAssigned >= start && s.DateAssigned < end);
            }
            var supportedOrphanIds = filtered.Select(s => s.OrphanID).Distinct();
            return supportedOrphanIds.Count();
        }

        //count donors having at least one sponsorship
        public async Task<int> GetActiveDonorsCountAsync(DateTime? month = null)
        {
            var all = await _sponsorshipRepository.GetAllAsync();
            var filtered = all.Where(s => s.Status == "Active" && !s.IsDeleted);

            if (month.HasValue)
            {
                var start = new DateTime(month.Value.Year, month.Value.Month, 1);
                var end = start.AddMonths(1);
                filtered = filtered.Where(s => s.DateAssigned >= start && s.DateAssigned < end);
            }
            var donorIds = filtered.Select(s => s.DonorID).Distinct();
            return donorIds.Count();
        }


        public async Task<List<SponsorshipDto>> GetRecentAssignmentsAsync(int count = 3)
        {
            var assignments = await _sponsorshipRepository.GetRecentAssignmentsAsync(count);
            return assignments.Select(s => new SponsorshipDto
            {
                SponsorshipID = s.SponsorshipID,
                Amount = s.Amount,
                OrphanID = (int)s.OrphanID,
                Orphan = s.Orphan,
                DonorID = (int)s.DonorID,
                Donor = s.Donor,
                DateAssigned = s.DateAssigned,
                Status = s.Status
               
                // add more fields as needed
            }).ToList();
        }


    }
}
