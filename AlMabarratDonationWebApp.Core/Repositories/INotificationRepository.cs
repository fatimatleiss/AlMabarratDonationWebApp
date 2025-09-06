using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories.Base;

namespace AlMabarratDonationWebApp.Core.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<List<Notification>> GetUnreadNotificationsForUserAsync(string userId);
        Task<List<string>> GetUserIdsByRolesAsync(params string[] roles);
        Task MarkAsReadAsync(int notificationId, string userId);

    }
}