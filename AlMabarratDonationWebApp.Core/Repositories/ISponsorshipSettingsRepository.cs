using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface ISponsorshipSettingsRepository : IRepository<SponsorshipSetting>
    {
        Task<SponsorshipSetting?> GetSingleAsync();
    }
}