using AlMabarratDonationWebApp.Application.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface ISponsorshipPaymentService
    {
        Task<List<SponsorshipPaymentDto>> GetUpcomingPaymentsAsync(int donorId, DateTime startDate, DateTime endDate);
        Task<bool> PayAsync(int paymentId);
        Task<bool> PostponeAsync(int paymentId);
        // Add to ISponsorshipPaymentService interface
        Task<List<SponsorshipPaymentDto>> GetRecentPaymentsAsync(int donorId);

    }

}
