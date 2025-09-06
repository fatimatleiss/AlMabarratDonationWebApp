using System;
using System.ComponentModel.DataAnnotations;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class SponsorshipRequestDto
    {
        public int SponsorshipRequestId { get; set; }

        public string AppUserId { get; set; }

        [Required(ErrorMessage = "Age Group is required")]
        public string? AgeGroup { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; }

        public string PaymentType { get; set; }

        [Required(ErrorMessage = "Sponsorship Type is required")]
        public string? SponsorshipType { get; set; }


        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public string Amount { get; set; } = string.Empty;  

        public decimal? CustomAmount { get; set; }

        public DateTime RequestedOn { get; set; }
        public bool IsHandled { get; set; }

        // From logged-in user
        public int DonorId { get; set; }
        public string DonorEmail { get; set; }
        public string DonorName { get; set; }
    }
}
