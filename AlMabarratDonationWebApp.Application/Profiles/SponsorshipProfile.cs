using AutoMapper;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Core.Entities;

namespace AlMabarratDonationWebApp.Application.MappingProfiles
{
    public class SponsorshipProfile : Profile
    {
        public SponsorshipProfile()
        {
            CreateMap<SponsorshipDto, Sponsorship>()
    .ForMember(dest => dest.SponsorshipRequestId, opt => opt.MapFrom(src => src.SponsorshipRequestId));

            CreateMap<Sponsorship, SponsorshipDto>()
            .ForMember(dest => dest.DonorName,
                opt => opt.MapFrom(src => src.Donor != null && src.Donor.AppUser != null
                    ? src.Donor.AppUser.FullName 
                    : ""))
             .ForMember(dest => dest.OrphanName, opt => opt.MapFrom(src => src.Orphan != null ? src.Orphan.FullName : ""));

        }
    }
}
