using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("SponsorshipPayment")]
public partial class SponsorshipPayment
{
    [Key]
    public int Id { get; set; }

    public int SponsorshipId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DueDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PaidDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [ForeignKey("SponsorshipId")]
    [InverseProperty("SponsorshipPayments")]
    public virtual Sponsorship Sponsorship { get; set; } = null!;
}
