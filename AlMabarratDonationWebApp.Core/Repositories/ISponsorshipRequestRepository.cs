using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface ISponsorshipRequestRepository : IRepository<SponsorshipRequest>
    {
        Task<SponsorshipRequest> GetByIdAsync(int id);

        Task<List<SponsorshipRequest>> GetUnhandledRequestsWithDonorAsync();

        Task UpdateAsync(SponsorshipRequest request);

        Task<List<SponsorshipRequest>> GetAllWithDonorAsync();

        Task<List<SponsorshipRequest>> GetRecentPendingRequestsAsync(int count = 3);
    }
}
