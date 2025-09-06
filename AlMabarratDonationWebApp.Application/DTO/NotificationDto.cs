using System;

namespace AlMabarratDonationWebApp.Application.DTO
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int NotificationTypeId { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateRead { get; set; }
        public bool IsRead { get; set; }
        public bool IsActive { get; set; }
        public string RecipientUserId { get; set; } = string.Empty;
        public string? TargetUrl { get; set; }
        public string? Severity { get; set; }
        public string? Role { get; set; }
        public string? SenderUserId { get; set; }
        public string? SenderEmail { get; set; }

    }
}
