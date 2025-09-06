using System;
using System.ComponentModel.DataAnnotations;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class CreateSponsorshipRequestDto
    {
        public int Id { get; set; }

        public string? AppUserId { get; set; }
        public int? DonorId { get; set; }

        [Required(ErrorMessage = "Age Group is required")]
        [Display(Name = "Age Group")]
        public string? AgeGroup { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; }

        [Display(Name = "Payment Type")]
        public string? PaymentType { get; set; }

        [Required(ErrorMessage = "Sponsorship Type is required")]
        [Display(Name = "Sponsorship Type")]
        public string? SponsorshipType { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public string Amount { get; set; } = string.Empty;

        [Range(1, double.MaxValue, ErrorMessage = "Custom amount must be greater than zero")]
        [DataType(DataType.Currency)]
        public decimal? CustomAmount { get; set; }

        public DateTime RequestedOn { get; set; }
        public bool IsHandled { get; set; }

        public CreateSponsorshipRequestDto()
        {
            RequestedOn = DateTime.UtcNow;
            IsHandled = false;
        }
    }
}
