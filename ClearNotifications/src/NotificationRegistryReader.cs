using Microsoft.Win32;

namespace ClearNotifications;

public static class NotificationRegistryReader
{
    private const string SettingsPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Notifications\Settings";

    public static IReadOnlyList<AppNotificationSettings> ReadAll()
    {
        var results = new List<AppNotificationSettings>();

        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
        using var settingsKey = baseKey.OpenSubKey(SettingsPath, writable: false);
        if (settingsKey is null)
            return results;

        foreach (var subKeyName in settingsKey.GetSubKeyNames())
        {
            using var appKey = settingsKey.OpenSubKey(subKeyName, writable: false);
            if (appKey is null) continue;

            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var valueName in appKey.GetValueNames())
            {
                values[valueName] = appKey.GetValue(valueName);
            }

            results.Add(new AppNotificationSettings(subKeyName, values));
        }

        return results;
    }
}