using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("Orphan")]
[Index("FullName", Name = "IX_Orphans_Name")]
public partial class Orphan
{
    [Key]
    public int OrphanID { get; set; }

    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfBirth { get; set; }

    [StringLength(10)]
    public string Gender { get; set; } = null!;

    [StringLength(50)]
    public string? LostParents { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateJoined { get; set; }

    [StringLength(100)]
    public string? MotherName { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    public string? Nationality { get; set; }

    [StringLength(255)]
    public string? HealthCondition { get; set; }

    public int? Age { get; set; }

    [StringLength(50)]
    public string? SponsorshipStatus { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Orphan")]
    public virtual ICollection<Sponsorship> Sponsorships { get; set; } = new List<Sponsorship>();
}
