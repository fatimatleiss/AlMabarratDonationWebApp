using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class SponsorshipPaymentDto
    {
        public int Id { get; set; }
        public int SponsorshipId { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string MonthGroup { get; set; } // Add this


    }
}
