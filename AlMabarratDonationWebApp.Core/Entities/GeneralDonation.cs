using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("GeneralDonation")]
public partial class GeneralDonation
{
    [Key]
    public int Id { get; set; }

    public int DonorId { get; set; }

    public int DonationTypeId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [StringLength(255)]
    public string? StripeSessionId { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [ForeignKey("DonationTypeId")]
    [InverseProperty("GeneralDonations")]
    public virtual DonationType DonationType { get; set; } = null!;

    [ForeignKey("DonorId")]
    [InverseProperty("GeneralDonations")]
    public virtual Donor Donor { get; set; } = null!;
}
