using AlMabarratDonationWebApp.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ICampaignRepository Campaigns { get; }
        IDonorRepository Donors { get; }
        INationalityRepository Nationalities { get; }
        INotificationRepository Notifications { get; }
        IOrphanRepository Orphans { get; }
        //IPaymentRepository Payments { get; }
        ISponsorshipPaymentRepository SponsorshipPayments { get; }
        ISponsorshipRepository Sponsorships { get; }
        ISponsorshipRequestRepository SponsorshipRequests { get; }
        ISponsorshipSettingsRepository SponsorshipSettings { get; }
        IStaffRepository Staff { get; }

        Task<int> CompleteAsync(); // Commit all changes
    }
}