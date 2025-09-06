using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;

namespace AlMabarratDonationWebApp.Core.Entities;

[Table("Notification")]
[Index("IsRead", Name = "IX_Notification_IsRead")]
[Index("RecipientUserId", Name = "IX_Notification_RecipientUserId")]
public partial class Notification
{
    [Key]
    public int NotificationId { get; set; }

    [StringLength(255)]
    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public int NotificationTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateRead { get; set; }

    public bool IsRead { get; set; }

    public string RecipientUserId { get; set; } = null!;

    [StringLength(255)]
    public string? TargetUrl { get; set; }

    [StringLength(50)]
    public string? Role { get; set; }

    [StringLength(450)]
    public string? SenderUserId { get; set; }

    [ForeignKey("NotificationTypeId")]
    [InverseProperty("Notifications")]
    public virtual NotificationType NotificationType { get; set; } = null!;

    [ForeignKey("RecipientUserId")]
    [InverseProperty("NotificationRecipientUsers")]
    public virtual AspNetUser RecipientUser { get; set; } = null!;

    [ForeignKey("SenderUserId")]
    [InverseProperty("NotificationSenderUsers")]
    public virtual AspNetUser? SenderUser { get; set; }
}
