using MediatR;
using AlMabarratDonationWebApp.Core.Repositories;
using System.Threading;
using System.Threading.Tasks;
using AlMabarratDonationWebApp.Application.Campaigns.Queries.AlMabarratDonationWebApp.Application.Campaigns.Queries;

namespace AlMabarratDonationWebApp.Application.Campaigns.Queries
{
    public class GetActiveCampaignsCountQueryHandler : IRequestHandler<GetActiveCampaignsCountQuery, int>
    {
        private readonly ICampaignRepository _campaignRepository;

        public GetActiveCampaignsCountQueryHandler(ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }

        public async Task<int> Handle(GetActiveCampaignsCountQuery request, CancellationToken cancellationToken)
        {
            return await _campaignRepository.GetActiveCampaignsCountAsync();
        }
    }
}
