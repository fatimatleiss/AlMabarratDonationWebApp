using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class OrphanService : IOrphanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrphanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<List<string>> GetAllNationalityNamesAsync()
    {
        var nationalities = await _unitOfWork.Nationalities.GetAllAsync();
        return nationalities
            .Where(n => !string.IsNullOrWhiteSpace(n.Name))
            .Select(n => n.Name)
            .Distinct()
            .OrderBy(n => n)
            .ToList();
    }

    public async Task<OrphanDto> CreateAsync(CreateOrphanDto dto)
    {
        var orphan = _mapper.Map<Orphan>(dto);
        var created = await _unitOfWork.Orphans.AddAsync(orphan);
        await _unitOfWork.CompleteAsync();
        return _mapper.Map<OrphanDto>(created);
    }

    public async Task<OrphanDto> UpdateAsync(UpdateOrphanDto dto)
    {
        var orphan = await _unitOfWork.Orphans.GetByIdAsync(dto.OrphanID);
        if (orphan == null || orphan.IsDeleted)
        {
            throw new Exception("Orphan not found");
        }

        _mapper.Map(dto, orphan);
        await _unitOfWork.Orphans.UpdateAsync(orphan);
        await _unitOfWork.CompleteAsync();
        return _mapper.Map<OrphanDto>(orphan);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var orphan = await _unitOfWork.Orphans.GetByIdAsync(id);
        if (orphan == null || orphan.IsDeleted)
            return false;

        var result = await _unitOfWork.Orphans.DeleteAsync(orphan);
        await _unitOfWork.CompleteAsync();
        return result;
    }

    public async Task<OrphanDto> GetByIdAsync(int id)
    {
        var orphan = await _unitOfWork.Orphans.GetByIdAsync(id);
        if (orphan == null || orphan.IsDeleted)
            throw new Exception("Orphan not found");

        return _mapper.Map<OrphanDto>(orphan);
    }

    public async Task<List<OrphanDto>> GetAllAsync()
    {
        var orphans = await _unitOfWork.Orphans.GetAllWithSponsorshipTypeAsync();
        return _mapper.Map<List<OrphanDto>>(orphans);
    }

    public async Task UpdateSponsorshipStatusAsync(int orphanId, string newStatus)
    {
        var orphan = await _unitOfWork.Orphans.GetByIdAsync(orphanId);
        if (orphan != null)
        {
            orphan.SponsorshipStatus = newStatus;
            await _unitOfWork.Orphans.UpdateAsync(orphan);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task<List<OrphanDto>> GetFilteredOrphansAsync(SponsorshipRequestDto request)
    {
        var orphans = await _unitOfWork.Orphans.GetAllWithSponsorshipTypeAsync();

        var filteredOrphans = orphans.Where(o =>
        {
            bool matchesSponsorshipType = true;
            if (!string.IsNullOrWhiteSpace(request.SponsorshipType) &&
                !request.SponsorshipType.Equals("Any", StringComparison.OrdinalIgnoreCase))
            {
                var st = request.SponsorshipType.ToLower();
                matchesSponsorshipType = o.Status?.ToLower().Contains(st.Contains("resident") ? "resident" : "home stayed") ?? false;
            }

            bool matchesGender = true;
            if (!string.IsNullOrWhiteSpace(request.Gender) &&
                !request.Gender.Equals("Any", StringComparison.OrdinalIgnoreCase))
            {
                matchesGender = o.Gender?.Equals(request.Gender, StringComparison.OrdinalIgnoreCase) ?? false;
            }

            bool matchesAgeGroup = true;
            if (!string.IsNullOrWhiteSpace(request.AgeGroup) &&
                !request.AgeGroup.Equals("Any", StringComparison.OrdinalIgnoreCase))
            {
                var ageGroup = request.AgeGroup.Trim().ToLower();

                matchesAgeGroup = ageGroup switch
                {
                    "0/5" or "0-5" => o.Age >= 0 && o.Age <= 5,
                    "6/10" or "6-10" => o.Age >= 6 && o.Age <= 10,
                    "11/15" or "11-15" => o.Age >= 11 && o.Age <= 15,
                    "16+" or "16plus" or "16 and above" => o.Age >= 16,
                    _ => true 
                };
            }

            return matchesSponsorshipType && matchesGender && matchesAgeGroup;
        }).ToList();

        return _mapper.Map<List<OrphanDto>>(filteredOrphans);
    }
    public async Task<int> GetTotalOrphansCountAsync()
    {
        return await _unitOfWork.Orphans.GetTotalOrphansCountAsync();
    }
}
