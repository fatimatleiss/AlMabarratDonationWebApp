using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("Contact")]
public partial class Contact
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(150)]
    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateSent { get; set; }

    public bool? IsReplied { get; set; }
}
