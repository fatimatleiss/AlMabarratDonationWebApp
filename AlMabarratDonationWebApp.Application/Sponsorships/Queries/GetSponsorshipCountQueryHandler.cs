using AlMabarratDonationWebApp.Application.Sponsorships.Queries;
using AlMabarratDonationWebApp.Core.Repositories;
using MediatR;


public class GetSponsorshipCountQueryHandler : IRequestHandler<GetSponsorshipCountQuery, int>
{
    private readonly ISponsorshipRepository _sponsorshipRepository;

    public GetSponsorshipCountQueryHandler(ISponsorshipRepository sponsorshipRepository)
    {
        _sponsorshipRepository = sponsorshipRepository;
    }

    public async Task<int> Handle(GetSponsorshipCountQuery request, CancellationToken cancellationToken)
    {
        return await _sponsorshipRepository.GetCountAsync(); 
    }
}
