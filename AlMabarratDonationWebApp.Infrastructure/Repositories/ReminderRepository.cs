using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class ReminderRepository : IReminderRepository
    {
        private readonly AppDbContext _context;

        public ReminderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SponsorshipPayment>> GetUpcomingDueSponsorshipPaymentsAsync(DateTime dueDate)
        {
            return await _context.SponsorshipPayments
                .Include(p => p.Sponsorship)
                    .ThenInclude(s => s.Donor)
                .Where(p =>
                    p.DueDate.Date == dueDate &&
                    p.Status == "Pending" &&
                    p.PaidDate == null)
                .ToListAsync();
        }
    }

}
