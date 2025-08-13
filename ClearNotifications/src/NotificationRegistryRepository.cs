using Microsoft.Win32;

namespace ClearNotifications;

public static class NotificationRegistryRepository
{
    private const string SettingsPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Notifications\Settings";

    public static string[] AppsToIgnore =
        { "Windows.Defender.SecurityCenter", "Windows.ActionCenter.UrgentNotification" };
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

    public static void SetShowInActionCenter(string appUserModelId, bool on)
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
        using var settingsKey = baseKey.OpenSubKey(SettingsPath, writable: true);
        
        if (settingsKey is null)
            throw new InvalidOperationException("Could not open the registry key for writing.");

        using var appKey = settingsKey.OpenSubKey(appUserModelId, writable: true) ??
                           settingsKey.CreateSubKey(appUserModelId);
        appKey.SetValue("ShowInActionCenter", on ? 1 : 0, RegistryValueKind.DWord);
    }
    
    public static void SetPlaySound(string appUserModelId, bool on)
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
        using var settingsKey = baseKey.OpenSubKey(SettingsPath, writable: true);
        
        if (settingsKey is null)
            throw new InvalidOperationException("Could not open the registry key for writing.");

        using var appKey = settingsKey.OpenSubKey(appUserModelId, writable: true) ??
                           settingsKey.CreateSubKey(appUserModelId);

        switch (on)
        {
            case false:
                appKey.SetValue("SoundFile", "", RegistryValueKind.String);
                break;
            default:
                appKey.DeleteValue("SoundFile");
                break;
        }
    }
}
