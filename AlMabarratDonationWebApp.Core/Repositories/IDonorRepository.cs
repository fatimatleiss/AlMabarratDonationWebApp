using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface IDonorRepository : IRepository<Donor>
    {
        List<Orphan> GetSponsoredOrphansByDonorId(int donorId);
        decimal GetTotalSponsorshipAmount(int donorId);
        int GetSponsoredOrphansCount(int donorId);
        List<Donor> SearchDonors(string searchTerm);
        Task<int> GetCountAsync();

        Task<Donor> GetByAppUserIdAsync(string appUserId);

    }
}
