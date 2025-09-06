using AlMabarratDonationWebApp.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface ISponsorshipRepository
    {
        Task<Sponsorship> GetByIdAsync(int id);
        Task<List<Sponsorship>> GetAllAsync();
        Task AddAsync(Sponsorship sponsorship);
        Task UpdateAsync(Sponsorship sponsorship);
        Task DeleteAsync(int id);
        Task<int> GetCountAsync();


        Task<bool> HasActiveSponsorshipAsync(int orphanId);

        Task<List<Sponsorship>> GetRecentAssignmentsAsync(int count = 3);


    }
}
