// ReminderService.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlMabarratDonationWebApp.Application.Interfaces.IServices;
using AlMabarratDonationWebApp.Core.Repositories;
using Microsoft.AspNetCore.Identity.UI.Services;

public class ReminderService : IReminderService
{
    private readonly ISponsorshipPaymentRepository _paymentRepo;
    private readonly IEmailSender _emailSender;

    public ReminderService(ISponsorshipPaymentRepository paymentRepo, IEmailSender emailSender)
    {
        _paymentRepo = paymentRepo;
        _emailSender = emailSender;
    }

    public async Task SendUpcomingPaymentRemindersAsync()
    {
        var reminderDate = DateTime.UtcNow.Date.AddDays(2);

        var upcomingPayments = await _paymentRepo
            .GetPaymentsWithSponsorshipAsync(reminderDate);

        foreach (var payment in upcomingPayments)
        {
            var donor = payment.Sponsorship?.Donor;
            if (donor == null || donor.AppUser == null || string.IsNullOrEmpty(donor.AppUser.FullName)) continue;

            var subject = "Reminder: Your Sponsorship Payment is Coming Up";
            var body = $@"
Dear {donor.AppUser.FullName},

This is a reminder that your sponsorship payment of {payment.Amount:C} is due on {payment.DueDate:MMMM dd, yyyy}.

Thank you for your ongoing support!

Al Mabarrat Team
";

            await _emailSender.SendEmailAsync(donor.AppUser.Email, subject, body);
        }
    }
}
