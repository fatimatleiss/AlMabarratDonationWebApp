using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("Sponsorship")]
[Index("Status", Name = "IX_Sponsorship_Status")]
public partial class Sponsorship
{
    public int? DonorID { get; set; }

    public int? OrphanID { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Amount { get; set; }

    public int? SponsorshipRequestId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateAssigned { get; set; }

    [StringLength(100)]
    public string? SponsorshipType { get; set; }

    [StringLength(100)]
    public string? PaymentType { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [Key]
    public int SponsorshipID { get; set; }

    public bool IsPaused { get; set; }

    public bool IsDeleted { get; set; }

    [ForeignKey("DonorID")]
    [InverseProperty("Sponsorships")]
    public virtual Donor? Donor { get; set; }

    [ForeignKey("OrphanID")]
    [InverseProperty("Sponsorships")]
    public virtual Orphan? Orphan { get; set; }

    [InverseProperty("Sponsorship")]
    public virtual ICollection<SponsorshipPayment> SponsorshipPayments { get; set; } = new List<SponsorshipPayment>();

    [ForeignKey("SponsorshipRequestId")]
    [InverseProperty("Sponsorships")]
    public virtual SponsorshipRequest? SponsorshipRequest { get; set; }
}
