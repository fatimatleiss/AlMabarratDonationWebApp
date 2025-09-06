using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class SponsorshipSettingsService : ISponsorshipSettingsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SponsorshipSettingsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<SponsorshipSettingsDto?> GetSettingsAsync()
        {
            var entity = await _unitOfWork.SponsorshipSettings.GetSingleAsync();
            return entity == null ? null : _mapper.Map<SponsorshipSettingsDto>(entity);
        }

        public async Task AddSettingsAsync(SponsorshipSettingsDto dto)
        {
            var entity = _mapper.Map<SponsorshipSetting>(dto);
            await _unitOfWork.SponsorshipSettings.AddAsync(entity);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateSettingsAsync(SponsorshipSettingsDto dto)
        {
            var entity = await _unitOfWork.SponsorshipSettings.GetByIdAsync(dto.Id);
            if (entity == null) return;

            _mapper.Map(dto, entity);
            await _unitOfWork.SponsorshipSettings.UpdateAsync(entity);
            await _unitOfWork.CompleteAsync();
        }
    }
}
