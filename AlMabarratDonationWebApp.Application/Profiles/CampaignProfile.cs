using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using AutoMapper;

namespace AlMabarratDonationWebApp.Application.Mappings
{
    public class CampaignProfile : Profile
    {
        public CampaignProfile()
        {
            CreateMap<Campaign, CampaignDto>();
            CreateMap<CampaignDto, Campaign>()
    .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
    .ForMember(dest => dest.CurrentAmount, opt => opt.MapFrom(src => src.CurrentAmount))
    .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country))
    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
    .ForMember(dest => dest.MediaURLs, opt => opt.MapFrom(src => src.MediaURLs));

        }
    }
}
