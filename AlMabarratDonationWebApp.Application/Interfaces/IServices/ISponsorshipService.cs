using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using AlMabarratDonationWebApp.Application.DTO;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface ISponsorshipService
    {
        Task<List<SponsorshipDto>> GetAllAsync();
        Task CreateAsync(SponsorshipDto dto);
        Task UpdateAsync(SponsorshipDto dto);
        Task DeleteAsync(int id);
        Task AssignOrphanAsync(SponsorshipDto dto);
        Task TogglePauseAsync(int sponsorshipId);
        Task CancelAsync(int sponsorshipId);

        // With optional month parameter
        Task<int> GetOrphansSupportedCountAsync(DateTime? month = null);
        Task<int> GetActiveSponsorshipsCountAsync(DateTime? month = null);
        Task<int> GetActiveDonorsCountAsync(DateTime? month = null);


        Task<List<SponsorshipDto>> GetRecentAssignmentsAsync(int count = 3);

    }
}
