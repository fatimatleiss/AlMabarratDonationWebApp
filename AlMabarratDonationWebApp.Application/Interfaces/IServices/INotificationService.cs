using AlMabarratDonationWebApp.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface INotificationService
    {
        Task SendNotificationAsync(NotificationDto notificationDto);
        Task SendToRolesAsync(NotificationDto notificationDto, params string[] roles);
        Task MarkAsReadAsync(int notificationId, string userId);

    }

}
