using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class CampaignRepository : Repository<Campaign>, ICampaignRepository
    {
        private readonly AppDbContext _context;

        public CampaignRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Campaign>> GetActiveCampaignsAsync()
        {
            return await _context.Campaigns
                .Where(c => c.IsActive == true && c.IsDeleted != true)
                .ToListAsync();
        }

        public async Task<int> GetActiveCampaignsCountAsync()
        {
            return await _context.Campaigns
                .Where(c => c.IsActive == true && c.IsDeleted != true)
                .CountAsync();
        }
        public async Task<Campaign> GetLatestAsync()
        {
            return await _context.Campaigns
    .OrderByDescending(c => c.CampaignID)
    .FirstOrDefaultAsync();

        }
        public async Task<Campaign> GetTopRaisedCampaignAsync()
        {
            return await _context.Campaigns
                .Where(c => !c.IsDeleted) // Ensure only active campaigns
                .OrderByDescending(c => c.CurrentAmount)
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Campaign>> GetCompletedCampaignsAsync()
        {
            return await _context.Campaigns
.Where(c => c.IsDeleted == false && c.IsActive == false)
                .ToListAsync();
        }



    }

}
