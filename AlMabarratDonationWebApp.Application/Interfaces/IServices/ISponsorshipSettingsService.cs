using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface ISponsorshipSettingsService
    {
        Task AddSettingsAsync(SponsorshipSettingsDto dto);
        Task<SponsorshipSettingsDto> GetSettingsAsync();
        Task UpdateSettingsAsync(SponsorshipSettingsDto dto);

       
    }
}
