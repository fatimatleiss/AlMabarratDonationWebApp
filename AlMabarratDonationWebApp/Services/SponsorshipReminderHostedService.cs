using AlMabarratDonationWebApp.Application.Interfaces.IServices;

namespace AlMabarratDonationWebApp.Services
{
    public class SponsorshipReminderHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public SponsorshipReminderHostedService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var reminderService = scope.ServiceProvider.GetRequiredService<IReminderService>();

                await reminderService.SendUpcomingPaymentRemindersAsync();

                await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
                //await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            }
        }
    }


}
