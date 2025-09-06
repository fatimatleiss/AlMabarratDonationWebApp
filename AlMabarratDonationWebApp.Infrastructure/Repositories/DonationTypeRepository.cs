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
    public class DonationTypeRepository : IDonationTypeRepository
    {
        private readonly AppDbContext _context;

        public DonationTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DonationType>> GetAllAsync()
        {
            return await _context.DonationTypes.ToListAsync();
        }
    }

}
