using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Campaigns.Queries
{
    using MediatR;

    namespace AlMabarratDonationWebApp.Application.Campaigns.Queries
    {
        public class GetActiveCampaignsCountQuery : IRequest<int>
        {
        }
    }

}
