using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class SponsorshipSettingsDto
    {
        public int Id { get; set; }
        public decimal MinimumAmount { get; set; }
        public decimal YearlyFull { get; set; }

        public decimal Monthly => Math.Round(YearlyFull / 12, 2);
        public decimal Seasonal => Math.Round(YearlyFull / 3, 2);
        public decimal HalfYear => Math.Round(YearlyFull / 2, 2);
    }

}
