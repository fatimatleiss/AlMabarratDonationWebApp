using System;
using System.ComponentModel.DataAnnotations;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class CreateOrphanDto
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z\s'-]+$", ErrorMessage = "Full Name can only contain letters, spaces, apostrophes, and hyphens.")]
        public string FullName { get; set; } = null!;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; } = null!;

        [Required]
        public int Age { get; set; }
        [Required]
        public string? LostParents { get; set; }
        [Required]
        public string? Status { get; set; }

        [Required]
        public DateTime DateJoined { get; set; }

        [Required]
        [RegularExpression(@"^[a-zA-Z\s'-]+$", ErrorMessage = "Mother's Name can only contain letters, spaces, apostrophes, and hyphens.")]
        public string MotherName { get; set; } = null!;

        [Required]
        public string Nationality { get; set; } = null!;

        [Required]
        public string HealthCondition { get; set; } = null!;
    }
}
