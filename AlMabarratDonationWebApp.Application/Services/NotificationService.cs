using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using System;
using System.Threading.Tasks;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task SendNotificationAsync(NotificationDto dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
        if (string.IsNullOrEmpty(dto.RecipientUserId))
            throw new ArgumentException("RecipientUserId cannot be null or empty", nameof(dto.RecipientUserId));

        var notification = new Notification
        {
            Title = dto.Title ?? string.Empty,
            Message = dto.Message ?? string.Empty,
            NotificationTypeId = dto.NotificationTypeId,
            RecipientUserId = dto.RecipientUserId,
            SenderUserId = dto.SenderUserId,
            TargetUrl = dto.TargetUrl,
            Role = dto.Role,
            DateCreated = DateTime.UtcNow,
            DateRead = null,
            IsRead = false
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.CompleteAsync(); // Commit changes
    }

    public async Task SendToRolesAsync(NotificationDto dto, params string[] roles)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
        if (roles == null || roles.Length == 0)
            throw new ArgumentException("At least one role must be provided", nameof(roles));

        var userIds = await _unitOfWork.Notifications.GetUserIdsByRolesAsync(roles);

        foreach (var userId in userIds)
        {
            var copy = new NotificationDto
            {
                Title = dto.Title,
                Message = dto.Message,
                NotificationTypeId = dto.NotificationTypeId,
                TargetUrl = dto.TargetUrl,
                Severity = dto.Severity,
                Role = dto.Role,
                RecipientUserId = userId,
                SenderUserId = dto.SenderUserId
            };

            await SendNotificationAsync(copy);
        }
    }

    public async Task MarkAsReadAsync(int notificationId, string userId)
    {
        await _unitOfWork.Notifications.MarkAsReadAsync(notificationId, userId);
        await _unitOfWork.CompleteAsync(); // Commit changes
    }
}
