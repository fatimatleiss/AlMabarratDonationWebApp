using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;
using AutoMapper;

namespace AlMabarratDonationWebApp.Application.Mappings
{
    public class SponsorshipSettingsProfile : Profile
    {
        public SponsorshipSettingsProfile()
        {
            CreateMap<SponsorshipSetting, SponsorshipSettingsDto>().ReverseMap();
        }
    }
}
