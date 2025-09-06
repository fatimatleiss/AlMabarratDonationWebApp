using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

public class OrphanRepository : Repository<Orphan>, IOrphanRepository
{
    public OrphanRepository(AppDbContext context) : base(context) { }

    public async Task<List<Orphan>> GetSponsoredOrphansAsync()
    {
        return await _context.Orphans
            .AsNoTracking()
            .Where(o => o.SponsorshipStatus == "Sponsored" && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Orphan>> GetUnsponsoredOrphansAsync()
    {
        return await _context.Orphans
            .AsNoTracking()
            .Where(o => o.SponsorshipStatus == "Unsponsored" && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Orphan>> GetOrphansByAgeRangeAsync(int minAge, int maxAge)
    {
        return await _context.Orphans
            .AsNoTracking()
            .Where(o => o.Age >= minAge && o.Age <= maxAge && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Orphan>> GetOrphansByDonorIdAsync(int donorId)
    {
        return await _context.Sponsorships
            .AsNoTracking()
            .Where(s => s.DonorID == donorId)
            .Select(s => s.Orphan)
            .Where(o => o != null && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task<Donor> GetSponsorByOrphanIdAsync(int orphanId)
    {
        var sponsorship = await _context.Sponsorships
            .AsNoTracking()
            .Include(s => s.Donor)
            .FirstOrDefaultAsync(s => s.OrphanID == orphanId);

        return sponsorship?.Donor!;
    }

    public void AssignSponsor(int orphanId, int donorId)
    {
        var sponsorship = new Sponsorship
        {
            OrphanID = orphanId,
            DonorID = donorId
        };

        _context.Sponsorships.Add(sponsorship);

        var orphan = _context.Orphans.Find(orphanId);
        if (orphan != null)
        {
            orphan.SponsorshipStatus = "Sponsored";
            _context.Orphans.Update(orphan);
        }

        _context.SaveChanges();
    }

    public void RemoveSponsor(int orphanId)
    {
        var sponsorships = _context.Sponsorships
            .Where(s => s.OrphanID == orphanId)
            .ToList();

        if (sponsorships.Any())
        {
            _context.Sponsorships.RemoveRange(sponsorships);
        }

        var orphan = _context.Orphans.Find(orphanId);
        if (orphan != null)
        {
            orphan.SponsorshipStatus = "Unsponsored";
            _context.Orphans.Update(orphan);
        }

        _context.SaveChanges();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Orphans.CountAsync();
    }

    public async Task<Orphan> GetByIdAsync(int id)
    {
        return await _context.Orphans
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrphanID == id);
    }

    public async Task UpdateAsync(Orphan orphan)
    {
        _context.Orphans.Update(orphan);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Orphan>> GetAllWithSponsorshipTypeAsync()
    {
        var orphans = await _context.Orphans
            .Where(o => !o.IsDeleted)
            .ToListAsync();

        foreach (var orphan in orphans)
        {
            if (orphan.SponsorshipStatus == "Sponsored")
            {
                var latestSponsorship = await _context.Sponsorships
                    .Where(s => s.OrphanID == orphan.OrphanID)
                    .OrderByDescending(s => s.DateAssigned)
                    .FirstOrDefaultAsync();

            }
        }

        return orphans;
    }
    public async Task<int> GetTotalOrphansCountAsync()
    {
        return await _context.Orphans.CountAsync();
    }
}
