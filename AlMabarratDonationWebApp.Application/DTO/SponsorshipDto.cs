using AlMabarratDonationWebApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.DTO
{
    
  public class SponsorshipDto
{
    public int DonorID { get; set; }
    public string AppUserId { get; set; }
    public int OrphanID { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Amount { get; set; }

    public int Id { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateAssigned { get; set; }

    [StringLength(100)]
    public string SponsorshipType { get; set; }

    [StringLength(100)]
    public string PaymentType { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [Key]
    public int SponsorshipID { get; set; }

    public bool IsPaused { get; set; }
    public bool IsDeleted { get; set; }

    public int? SponsorshipRequestId { get; set; } // nullable in case not all sponsorships come from a request
    public string DonorName { get; set; } = string.Empty;
    public string OrphanName { get; set; } = string.Empty;

    // Navigation properties
    [JsonIgnore] public virtual Donor? Donor { get; set; }
    [JsonIgnore] public virtual Orphan? Orphan { get; set; }
    [JsonIgnore] public virtual SponsorshipRequest? SponsorshipRequest { get; set; }
}

}
