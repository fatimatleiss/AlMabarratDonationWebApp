using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("DonationType")]
[Index("Name", Name = "UQ__Donation__737584F6C1C13BCA", IsUnique = true)]
public partial class DonationType
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [InverseProperty("DonationType")]
    public virtual ICollection<GeneralDonation> GeneralDonations { get; set; } = new List<GeneralDonation>();
}
