using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class SponsorshipRepository : ISponsorshipRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<SponsorshipRepository> _logger;

    public SponsorshipRepository(AppDbContext context, ILogger<SponsorshipRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<List<Sponsorship>> GetAllAsync()
    {
        _logger.LogInformation("Retrieving all sponsorships with related data.");
        return await _context.Sponsorships
            .AsNoTracking()
            .Include(s => s.Donor)
                .ThenInclude(d => d.AppUser)
            .Include(s => s.Orphan)
            .Include(s => s.SponsorshipRequest)
            .ToListAsync();
    }

    public async Task AddAsync(Sponsorship sponsorship)
    {
        try
        {
            _logger.LogInformation("Adding a new sponsorship for OrphanID: {OrphanID}, DonorID: {DonorID}, SponsorshipRequestId: {SponsorshipRequestId}",
                sponsorship.OrphanID, sponsorship.DonorID, sponsorship.SponsorshipRequestId);

            await _context.Sponsorships.AddAsync(sponsorship);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Sponsorship added successfully with ID {SponsorshipID}", sponsorship.SponsorshipID);
        }
        catch (Exception ex)
        {
            var detailedMessage = ex.InnerException?.Message ?? ex.Message;
            _logger.LogError(ex, "Failed to add sponsorship: {Message}", detailedMessage);
            throw new Exception("SponsorshipRepository - Save failed: " + detailedMessage, ex);
        }
    }

    public async Task<Sponsorship> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching sponsorship by ID {SponsorshipID}", id);
        return await _context.Sponsorships
            .AsNoTracking()
            .Include(s => s.Donor)
                .ThenInclude(d => d.AppUser)
            .Include(s => s.Orphan)
            .Include(s => s.SponsorshipRequest)
            .FirstOrDefaultAsync(s => s.SponsorshipID == id);
    }

    public async Task UpdateAsync(Sponsorship sponsorship)
    {
        _logger.LogInformation("Updating sponsorship ID {SponsorshipID}", sponsorship.SponsorshipID);
        _context.Sponsorships.Update(sponsorship);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Sponsorship ID {SponsorshipID} updated successfully.", sponsorship.SponsorshipID);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting sponsorship ID {SponsorshipID}", id);
        var sponsorship = await GetByIdAsync(id);
        if (sponsorship != null)
        {
            _context.Sponsorships.Remove(sponsorship);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Sponsorship ID {SponsorshipID} deleted successfully.", id);
        }
        else
        {
            _logger.LogWarning("Sponsorship ID {SponsorshipID} not found for deletion.", id);
        }
    }

    public async Task<bool> HasActiveSponsorshipAsync(int orphanId)
    {
        _logger.LogInformation("Checking for active sponsorships for orphan ID {OrphanID}", orphanId);
        return await _context.Sponsorships
            .AnyAsync(s => s.OrphanID == orphanId && !s.IsDeleted);
    }

    public async Task<List<Sponsorship>> GetRecentAssignmentsAsync(int count = 3)
    {
        _logger.LogInformation("Fetching {Count} recent active sponsorship assignments.", count);
        return await _context.Sponsorships
            .Include(s => s.Orphan)
            .Include(s => s.Donor).ThenInclude(d => d.AppUser)
            .Where(s => s.Status == "Active" && !s.IsDeleted)
            .OrderByDescending(s => s.DateAssigned)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync()
    {
        _logger.LogInformation("Counting total active (not deleted) sponsorships.");
        return await _context.Sponsorships
            .Where(c => c.IsDeleted != true)
            .CountAsync();
    }
}
