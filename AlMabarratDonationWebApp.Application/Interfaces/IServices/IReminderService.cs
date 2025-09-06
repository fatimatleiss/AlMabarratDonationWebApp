using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface IReminderService
    {
        Task SendUpcomingPaymentRemindersAsync();
    }

}
