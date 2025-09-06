using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Services
{
    public class DonationTypeService : IDonationTypeService
    {
        private readonly IDonationTypeRepository _repository;
        private readonly IMapper _mapper;

        public DonationTypeService(IDonationTypeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<DonationTypeDto>> GetAllAsync()
        {
            var types = await _repository.GetAllAsync();
            return _mapper.Map<List<DonationTypeDto>>(types);
        }
    }

}
