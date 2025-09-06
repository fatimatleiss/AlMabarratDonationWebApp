using AutoMapper;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _campaignRepository;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CampaignService(ICampaignRepository campaignRepository,IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _campaignRepository = campaignRepository;

        }

        //public async Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync()
        //{
        //    var campaigns = await _unitOfWork.Campaigns.GetAllAsync();
        //    var activeCampaigns = campaigns.Where(c => !c.IsDeleted);
        //    return _mapper.Map<IEnumerable<CampaignDto>>(activeCampaigns);
        //}
        public async Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync()
        {
            var activeCampaigns = await _campaignRepository.GetActiveCampaignsAsync();
            return _mapper.Map<IEnumerable<CampaignDto>>(activeCampaigns);
        }


        public async Task<CampaignDto> GetCampaignByIdAsync(int id)
        {
            var campaign = await _unitOfWork.Campaigns.GetByIdAsync(id);
            return _mapper.Map<CampaignDto>(campaign);
        }

        public async Task<CampaignDto> CreateCampaignAsync(CampaignDto campaignDto)
        {
            campaignDto.CreatedAt = DateTime.UtcNow;
            campaignDto.IsDeleted = false;

            if (campaignDto.EndDate <= campaignDto.StartDate)
                throw new ArgumentException("End date must be after start date.");

            var campaign = _mapper.Map<Campaign>(campaignDto);
            var result = await _unitOfWork.Campaigns.AddAsync(campaign);
            await _unitOfWork.CompleteAsync(); 

            return _mapper.Map<CampaignDto>(result);
        }

        public async Task<List<CampaignDto>> GetAllAsync()
        {
            var campaigns = await _unitOfWork.Campaigns.GetAllAsync();
            return _mapper.Map<List<CampaignDto>>(campaigns);
        }

        public async Task<bool> UpdateCampaignAsync(CampaignDto campaignDto)
        {
            var campaign = _mapper.Map<Campaign>(campaignDto);
            campaign.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Campaigns.UpdateAsync(campaign);
            await _unitOfWork.CompleteAsync(); 

            return true;
        }

        public async Task<bool> DeleteCampaignAsync(int id)
        {
            var campaign = await _unitOfWork.Campaigns.GetByIdAsync(id);
            if (campaign == null) return false;

            var deleted = await _unitOfWork.Campaigns.DeleteAsync(campaign);
            if (deleted)
            {
                await _unitOfWork.CompleteAsync(); 
            }

            return deleted;
        }
        public async Task<CampaignDto> GetLastCampaignAsync()
        {
            var campaign = await _unitOfWork.Campaigns.GetLatestAsync();
            return _mapper.Map<CampaignDto>(campaign);
        }
        public async Task<CampaignDto> GetTopRaisedCampaignAsync()
        {
            var campaign = await _unitOfWork.Campaigns.GetTopRaisedCampaignAsync();
            return _mapper.Map<CampaignDto>(campaign);
        }
        public async Task<bool> AddDonationToCampaignAsync(int campaignId, decimal donatedAmount)
        {
            var campaign = await _campaignRepository.GetByIdAsync(campaignId);
            if (campaign == null) return false;

            campaign.CurrentAmount += donatedAmount;

            if (campaign.CurrentAmount >= campaign.TargetAmount)
            {
                campaign.IsActive = false;
            }

            await _campaignRepository.UpdateAsync(campaign);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<CampaignDto>> GetCompletedCampaignsAsync()
        {
            var completedCampaigns = await _campaignRepository.GetCompletedCampaignsAsync();
            return _mapper.Map<IEnumerable<CampaignDto>>(completedCampaigns);
        }


    }
}
