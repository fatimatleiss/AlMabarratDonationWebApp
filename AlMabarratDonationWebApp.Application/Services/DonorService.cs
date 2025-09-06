using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class DonorService : IDonorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DonorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<int> AddDonorAsync(CreateDonorDto donorCreateDto)
        {
            var donor = _mapper.Map<Donor>(donorCreateDto);
            donor.CreationDate = DateTime.UtcNow;

            await _unitOfWork.Donors.AddAsync(donor);
            await _unitOfWork.CompleteAsync(); // Commit changes

            return donor.Id;
        }

        public async Task UpdateDonorAsync(int donorId, UpdateDonorDto donorUpdateDto)
        {
            var donor = await _unitOfWork.Donors.GetByIdAsync(donorId);
            if (donor == null)
                throw new KeyNotFoundException($"Donor with Id {donorId} not found.");

            _mapper.Map(donorUpdateDto, donor);
            await _unitOfWork.Donors.UpdateAsync(donor);
            await _unitOfWork.CompleteAsync(); // Commit update
        }

      
        public async Task<List<OrphanDto>> GetSponsoredOrphansByDonorIdAsync(int donorId)
        {
            var orphans = _unitOfWork.Donors.GetSponsoredOrphansByDonorId(donorId);
            var orphanDtos = _mapper.Map<List<OrphanDto>>(orphans);
            return orphanDtos;
        }

        public async Task<List<DonorDto>> GetAllDonorsAsync()
        {
            var donors = await _unitOfWork.Donors.GetAllAsync();
            return _mapper.Map<List<DonorDto>>(donors);
        }

        public async Task<DonorDto?> GetDonorByIdAsync(int donorId)
        {
            var donor = await _unitOfWork.Donors.GetByIdAsync(donorId);
            return donor != null ? _mapper.Map<DonorDto>(donor) : null;
        }

        public async Task<UpdateDonorDto?> GetDonorForUpdateAsync(int donorId)
        {
            var donor = await _unitOfWork.Donors.GetByIdAsync(donorId);
            return donor != null ? _mapper.Map<UpdateDonorDto>(donor) : null;
        }

        public async Task DeleteDonorAsync(int donorId, string reason)
        {
            var donor = await _unitOfWork.Donors.GetByIdAsync(donorId);
            if (donor == null)
                throw new KeyNotFoundException($"Donor with Id {donorId} not found.");

            donor.IsDeleted = true;
            donor.DeletionDate = DateTime.UtcNow;
            donor.DeletionReason = reason;

            await _unitOfWork.Donors.UpdateAsync(donor);
            await _unitOfWork.CompleteAsync(); // Commit delete (soft delete)
        }

        public async Task<DonorDto> GetByAppUserIdAsync(string appUserId)
        {
            var donor = await _unitOfWork.Donors.GetByAppUserIdAsync(appUserId);
            return _mapper.Map<DonorDto>(donor);
        }
    }
}
