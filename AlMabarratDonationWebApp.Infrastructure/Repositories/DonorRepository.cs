using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AlMabarratDonationWebApp.Infrastructure.Repositories
{
    public class DonorRepository : IDonorRepository
    {
        private readonly AppDbContext _context;

        public DonorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Donor>> GetAllAsync()
        {
            // Optimized:
            // - Filter deleted early
            // - Use AsNoTracking since it's read-only
            // - Include only necessary navigation properties (if needed)
            return await _context.Donors
                .Where(d => !d.IsDeleted)
                .Include(d => d.AppUser)
                .AsNoTracking()
                .ToListAsync();
        }

        //public async Task<IReadOnlyList<Donor>> GetAsync(Expression<Func<Donor, bool>> predicate)
        //{
        //    // Added AsNoTracking since this is a read operation
        //    return await _context.Donors
        //        .Where(predicate)
        //        .AsNoTracking()
        //        .ToListAsync();
        //}
        public async Task<IReadOnlyList<Donor>> GetAsync(Expression<Func<Donor, bool>> predicate)
        {
            return await _context.Donors
                .Where(predicate)
                .Include(d => d.AppUser)    // Add this Include
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Donor> GetByIdAsync(int id)
        {
            // Added AsNoTracking since presumably this is read-only
            return await _context.Donors
                .Where(d => !d.IsDeleted)
                .Include(d => d.Sponsorships)
                //.Include(d => d.Orphans) // Uncomment if needed but consider lazy loading or explicit loading
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Donor> AddAsync(Donor entity)
        {
            _context.Donors.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Donor entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Donor entity)
        {
            entity.IsDeleted = true;
            entity.DeletionDate = DateTime.UtcNow;
            _context.Entry(entity).State = EntityState.Modified;
            return await _context.SaveChangesAsync() > 0;
        }

        public List<Orphan> GetSponsoredOrphansByDonorId(int donorId)
        {
            return _context.Sponsorships
                .Where(s => s.DonorID == donorId)
                .Include(s => s.Orphan)
                .Select(s => s.Orphan)
                .AsNoTracking()
                .ToList();
        }



        public decimal GetTotalSponsorshipAmount(int donorId)
        {
            return _context.Sponsorships
                .Where(s => s.DonorID == donorId)
                .Sum(s => (decimal?)s.Amount) ?? 0m;
        }

        public int GetSponsoredOrphansCount(int donorId)
        {
            return _context.Sponsorships
                .Count(s => s.DonorID == donorId);
        }


    

       
        public List<Donor> SearchDonors(string searchTerm)
        {
            return _context.Donors
                .Include(d => d.AppUser)
                .Where(d => !d.IsDeleted &&
                    (d.AppUserId.Contains(searchTerm) ||
                     d.Address.Contains(searchTerm) ||
                     d.City.Contains(searchTerm) ||
                     d.Country.Contains(searchTerm)))
                .AsNoTracking()
                .ToList();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.Donors
                .Where(d => !d.IsDeleted)
                .CountAsync();
        }

        public async Task<Donor> GetByAppUserIdAsync(string appUserId)
        {
            // Added AsNoTracking
            return await _context.Donors
                .Include(d => d.AppUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.AppUserId == appUserId);
        }
    }
}
