using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.EntityFrameworkCore;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class SponsorshipRequestRepository : Repository<SponsorshipRequest>, ISponsorshipRequestRepository
    {
        public SponsorshipRequestRepository(AppDbContext context) : base(context) { }

        public async Task<SponsorshipRequest> GetByIdAsync(int id)
        {
            return await _context.SponsorshipRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(sr => sr.Id == id);
        }

        public async Task<List<SponsorshipRequest>> GetAllWithDonorAsync()
        {
            return await _context.SponsorshipRequests
                .AsNoTracking()
                .Include(sr => sr.AppUser)
                .ToListAsync();
        }

        public async Task<List<SponsorshipRequest>> GetUnhandledRequestsWithDonorAsync()
        {
            return await _context.SponsorshipRequests
                .AsNoTracking()
                .Include(sr => sr.AppUser)
                .Where(sr => !sr.IsHandled)
                .ToListAsync();
        }

        public async Task UpdateAsync(SponsorshipRequest request)
        {
            _context.SponsorshipRequests.Update(request);
            await _context.SaveChangesAsync();
        }
        public async Task<List<SponsorshipRequest>> GetRecentPendingRequestsAsync(int count = 3)
        {
            var requests = await _context.SponsorshipRequests
                .Include(sr => sr.AppUser)   // Join to AspNetUsers for donor email
                .Where(sr => !sr.IsHandled)  // Only pending requests
                .OrderByDescending(sr => sr.RequestedOn)
                .Take(count)
                .ToListAsync();

            return requests;
        }


    }
}
