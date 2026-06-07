using BlazorNotify.Config;

namespace BlazorNotify.Services
{
    public class NotificationService
    {
        private readonly NotificationConfig _config;

        public NotificationService(NotificationConfig config)
            => _config = config;

        public Task<List<string>> GetNotificationsAsync(int? count = null)
        {
            int n = count ?? _config.DefaultNumberOfNotifications;
            var list = Enumerable.Range(1, n)
                .Select(i => $"Notification #{i}: Message at {DateTime.Now:HH:mm:ss}")
                .ToList();
            return Task.FromResult(list);
        }
    }
}