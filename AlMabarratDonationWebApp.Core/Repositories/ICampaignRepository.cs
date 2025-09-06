using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface ICampaignRepository : IRepository<Campaign>
    {
        
        Task<IEnumerable<Campaign>> GetActiveCampaignsAsync();
        Task<int> GetActiveCampaignsCountAsync();
        Task<Campaign> GetLatestAsync();
        Task<Campaign> GetTopRaisedCampaignAsync();
        Task<IEnumerable<Campaign>> GetCompletedCampaignsAsync();

    }

}
