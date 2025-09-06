using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using AlMabarratDonationWebApp.Core.Repositories;
using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.AspNetCore.Identity;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using System.Security.Claims;

[Authorize]
public class NotificationController : Controller
{
    private readonly INotificationRepository _notificationRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly INotificationService _notificationService;



    public NotificationController(INotificationRepository notificationRepository, UserManager<AppUser> userManager, INotificationService notificationService)
    {
        _notificationRepository = notificationRepository;
        _userManager = userManager;
        _notificationService = notificationService;

    }

    [HttpGet]
    public async Task<JsonResult> GetMyNotifications()
    {
        var userId = _userManager.GetUserId(User);

        var notifications = await _notificationRepository.GetUnreadNotificationsForUserAsync(userId);

        var result = new List<object>();

        foreach (var n in notifications)
        {
            string senderEmail = "Unknown";

            if (!string.IsNullOrEmpty(n.SenderUserId))
            {
                var senderUser = await _userManager.FindByIdAsync(n.SenderUserId);
                senderEmail = senderUser?.Email ?? "Unknown";
            }

            result.Add(new
            {
                n.NotificationId,
                n.Title,
                n.Message,
                n.IsRead,

                UserEmail = senderEmail
            });
        }

        return Json(result);
    }


    [HttpPost]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); 
        if (userId == null)
            return Unauthorized();

        await _notificationService.MarkAsReadAsync(notificationId, userId);
        return Ok();
    }

}
