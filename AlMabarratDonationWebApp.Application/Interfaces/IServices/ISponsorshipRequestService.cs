using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface ISponsorshipRequestService
    {
        Task CreateSponsorshipRequestAsync(CreateSponsorshipRequestDto dto, string userId);
        Task<List<SponsorshipRequestDto>> GetAllAsync();

        Task<SponsorshipRequestDto> GetByIdAsync(int id);

        Task MarkAsHandledAsync(int requestId);

        Task<List<SponsorshipRequestDto>> GetUnhandledAsync();

        Task<int> GetPendingRequestsCountAsync(DateTime? month = null);

        Task<List<SponsorshipRequestDto>> GetRecentPendingRequestsAsync(int count = 3);


    }
}
