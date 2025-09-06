using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class SponsorshipSettingsRepository : Repository<SponsorshipSetting>, ISponsorshipSettingsRepository
    {
        public SponsorshipSettingsRepository(AppDbContext context) : base(context) { }

        public async Task<SponsorshipSetting?> GetSingleAsync()
        {
            return await _context.SponsorshipSettings.FirstOrDefaultAsync();
        }
    }
}
