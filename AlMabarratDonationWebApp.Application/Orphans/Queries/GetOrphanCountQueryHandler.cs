using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Orphans.Queries
{

    public class GetOrphanCountQueryHandler : IRequestHandler<GetOrphanCountQuery, int>
    {
        private readonly IOrphanRepository _orphanRepository;

        public GetOrphanCountQueryHandler(IOrphanRepository orphanRepository)
        {
            _orphanRepository = orphanRepository;
        }

        public async Task<int> Handle(GetOrphanCountQuery request, CancellationToken cancellationToken)
        {
            return await _orphanRepository.GetCountAsync();
        }
    }

}
