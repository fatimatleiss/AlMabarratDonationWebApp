using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore; // Correct for EF Core
using System.Linq.Expressions;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class SponsorshipPaymentRepository : Repository<SponsorshipPayment>, ISponsorshipPaymentRepository
    {
        public SponsorshipPaymentRepository(AppDbContext context) : base(context) { }
        public async Task<IReadOnlyList<SponsorshipPayment>> GetUpcomingByDonorIdAsync(int donorId, DateTime startDate, DateTime endDate)
        {
            return await _context.SponsorshipPayments
                .Include(sp => sp.Sponsorship)
                .Where(sp => sp.Sponsorship.DonorID == donorId
                             && (sp.Status == "Pending" || sp.Status == "Postponed")
                             && sp.DueDate >= startDate
                             && sp.DueDate <= endDate
                             && sp.Sponsorship.Status != "Cancelled" 
                             && (sp.Sponsorship.IsPaused == false))   
                .OrderBy(sp => sp.DueDate)
                .ToListAsync();
        }


        public async Task<IReadOnlyList<SponsorshipPayment>> GetRecentByDonorIdAsync(int donorId)
        {
            return await _context.SponsorshipPayments
                .Where(sp => sp.Sponsorship.DonorID == donorId && sp.Status == "Paid")
                .OrderByDescending(sp => sp.PaidDate)
                .Take(10)
                .ToListAsync();
        }
        public async Task<List<SponsorshipPayment>> GetPaymentsWithSponsorshipAsync(DateTime dueDate)
        {
            return await _context.SponsorshipPayments
                .Include(p => p.Sponsorship)
                    .ThenInclude(s => s.Donor)
                        .ThenInclude(d => d.AppUser)
                .Where(p => p.DueDate.Date == dueDate
                            && p.PaidDate == null
                            && p.Status == "Pending"
                            && p.Sponsorship.Status != "Cancelled"  // not cancelled
                            && (p.Sponsorship.IsPaused == false))   // not paused
                .ToListAsync();
        }


    }

}
