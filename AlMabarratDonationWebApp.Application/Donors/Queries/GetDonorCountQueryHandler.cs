using AlMabarratDonationWebApp.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Donors.Queries
{
    public class GetDonorCountQueryHandler : IRequestHandler<GetDonorCountQuery, int>
    {
        private readonly IDonorRepository _donorRepository;

        public GetDonorCountQueryHandler(IDonorRepository donorRepository)
        {
            _donorRepository = donorRepository;
        }

        public async Task<int> Handle(GetDonorCountQuery request, CancellationToken cancellationToken)
        {
            return await _donorRepository.GetCountAsync();
        }
    }

}
