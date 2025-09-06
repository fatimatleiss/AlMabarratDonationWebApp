using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface ICampaignService
    {
        Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync();
        Task<CampaignDto> GetCampaignByIdAsync(int id);
        Task<CampaignDto> CreateCampaignAsync(CampaignDto campaignDto);
        Task<bool> UpdateCampaignAsync(CampaignDto campaignDto);
        Task<bool> DeleteCampaignAsync(int id);
        Task<List<CampaignDto>> GetAllAsync();
        Task<CampaignDto> GetLastCampaignAsync();
        Task<CampaignDto> GetTopRaisedCampaignAsync();
        Task<bool> AddDonationToCampaignAsync(int campaignId, decimal donatedAmount);
        Task<IEnumerable<CampaignDto>> GetCompletedCampaignsAsync();

    }

}
