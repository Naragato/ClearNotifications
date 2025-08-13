using Windows.UI.Notifications;

namespace ClearNotifications;

public class Notifications
{
    public void ClearNotifications(TimeSpan timeRange)
    {
        var manager = ToastNotificationManager.GetDefault();
        var notifications = NotificationRegistryRepository.ReadAll();
        var cutoff = DateTime.Now - timeRange;
        foreach (var notification in notifications)
        {
            if (NotificationRegistryRepository.AppsToIgnore.Contains(notification.AppUserModelId))
            {
                continue;
            }

            NotificationRegistryRepository.SetShowInActionCenter(notification.AppUserModelId, false);
            NotificationRegistryRepository.SetPlaySound(notification.AppUserModelId, false);

            if (!notification.Values.TryGetValue("LastNotificationAddedTime", out var v)
                || v is not long lastShown
                || lastShown >= cutoff.ToFileTime())
            {
                continue;
            }

            try
            {
                manager.History.Clear(notification.AppUserModelId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}