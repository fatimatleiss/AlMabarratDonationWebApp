using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface ISponsorshipPaymentRepository : IRepository<SponsorshipPayment>
    {
        Task<IReadOnlyList<SponsorshipPayment>> GetUpcomingByDonorIdAsync(int donorId, DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<SponsorshipPayment>> GetRecentByDonorIdAsync(int donorId);
        Task<List<SponsorshipPayment>> GetPaymentsWithSponsorshipAsync(DateTime dueDate);

    }

}
