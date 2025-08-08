namespace ClearNotifications;

public sealed record AppNotificationSettings(string AppUserModelId, IReadOnlyDictionary<string, object?> Values);