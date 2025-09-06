using AlMabarratDonationWebApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface IDonationTypeRepository
    {
        Task<List<DonationType>> GetAllAsync();
    }

}
