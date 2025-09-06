using AlMabarratDonationWebApp.Core.Entities;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Infrastructure.Data;
using AlMabarratDonationWebApp.Infrastructure.Repositories.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public NotificationRepository(AppDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        : base(context)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task AddAsync(Notification notification)
    {
        if (notification == null) throw new ArgumentNullException(nameof(notification));

        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public async Task<List<string>> GetUserIdsByRolesAsync(params string[] roles)
    {
        if (roles == null || roles.Length == 0)
            return new List<string>();

        var userIds = new HashSet<string>();

        foreach (var role in roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role);
                foreach (var user in usersInRole)
                {
                    userIds.Add(user.Id);
                }
            }
        }

        return userIds.ToList();
    }

    public async Task<List<Notification>> GetUnreadNotificationsForUserAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return new List<Notification>();

        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientUserId == userId && !n.IsRead )
            .OrderByDescending(n => n.DateCreated)
            .Take(10)
            .ToListAsync();
    }

    public async Task MarkAsReadAsync(int notificationId, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return;

        var notification = await GetByIdAsync(notificationId);

        if (notification == null || notification.RecipientUserId != userId || notification.IsRead)
            return;

        notification.IsRead = true;
        _context.Notifications.Update(notification); // Explicit update

        await _context.SaveChangesAsync();
    }
}
