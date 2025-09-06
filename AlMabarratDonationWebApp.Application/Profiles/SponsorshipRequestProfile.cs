using AutoMapper;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;

namespace AlMabarratDonationWebApp.Application.MappingProfiles
{
    public class SponsorshipRequestProfile : Profile
    {
        public SponsorshipRequestProfile()
        {
            CreateMap<SponsorshipRequest, SponsorshipRequestDto>();
            CreateMap<SponsorshipRequest, SponsorshipRequestDto>()
             .ForMember(dest => dest.SponsorshipRequestId, opt => opt.MapFrom(src => src.Id));

            CreateMap<SponsorshipRequest, SponsorshipRequestDto>().ReverseMap();
            CreateMap<CreateSponsorshipRequestDto, SponsorshipRequest>();
            CreateMap<UpdateSponsorshipRequestDto, SponsorshipRequest>();
        }
    }
}
