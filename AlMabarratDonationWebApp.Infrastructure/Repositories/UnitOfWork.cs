
using System;
using System.Threading.Tasks;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public ICampaignRepository Campaigns { get; }
        public IDonorRepository Donors { get; }
        public INationalityRepository Nationalities { get; }
        public INotificationRepository Notifications { get; }
        public IOrphanRepository Orphans { get; }
        //public IPaymentRepository Payments { get; }
        public ISponsorshipPaymentRepository SponsorshipPayments { get; }
        public ISponsorshipRepository Sponsorships { get; }
        public ISponsorshipRequestRepository SponsorshipRequests { get; }
        public ISponsorshipSettingsRepository SponsorshipSettings { get; }
        public IStaffRepository Staff { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            ICampaignRepository campaignRepository,
            IDonorRepository donorRepository,
            INationalityRepository nationalityRepository,
            INotificationRepository notificationRepository,
            IOrphanRepository orphanRepository,
            //IPaymentRepository paymentRepository,
            ISponsorshipPaymentRepository sponsorshipPaymentRepository,
            ISponsorshipRepository sponsorshipRepository,
            ISponsorshipRequestRepository sponsorshipRequestRepository,
            ISponsorshipSettingsRepository sponsorshipSettingsRepository,
            IStaffRepository staffRepository)
        {
            _context = context;

            Campaigns = campaignRepository;
            Donors = donorRepository;
            Nationalities = nationalityRepository;
            Notifications = notificationRepository;
            Orphans = orphanRepository;
            //Payments = paymentRepository;
            SponsorshipPayments = sponsorshipPaymentRepository;
            Sponsorships = sponsorshipRepository;
            SponsorshipRequests = sponsorshipRequestRepository;
            SponsorshipSettings = sponsorshipSettingsRepository;
            Staff = staffRepository;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
