# ClearNotifications

A small Windows utility/library that clears Action Center (toast) notifications for apps that have been inactive for a specified time window.

It scans the current user’s notification settings and clears the toast history for any app whose most recent notification is older than your chosen cutoff (for example, older than 10 minutes).

## Motivation

I primarily built this to run as a scheduled task so the notification panel stays tidy without manual effort. Ideally the OS would support a built‑in time-to-live (TTL) for notifications so they auto-expire after a set duration; until then, this tool approximates that behavior by periodically clearing notifications older than your chosen cutoff. This helps prevent a build-up of stale items in the panel.

## How it works (high level)

- Reads the current user’s registered toast-notification apps.
- Checks each app’s latest “last notification added time.”
- For apps that haven’t fired a notification since before the cutoff, clears that app’s toast history.

Note: Clearing is performed per app (using the app’s AUMID), so all toasts for that app are removed when it qualifies.

## Requirements

- OS: Windows 11 24H2 (build 26100) or later.
- SDK: .NET 9.0 SDK.
- Windows Runtime/Notifications API support (via the Windows SDK contracts).

No administrative privileges are required; the tool operates under the current user.

## Build

Using the .NET CLI:
```
powershell
# From the repository root
dotnet restore
dotnet build -c Release
```
The executable will be under:
- bin\Release\net9.0-windows10.0.26100.0\

## Run

By default, the application clears notifications for apps whose last notification is older than 10 minutes.

- Double-click the built executable, or
- Run it from a terminal:
```
powershell
.\bin\Release\net9.0-windows10.0.26100.0\ClearNotifications.exe
```
Notes:
- The app is built as a WinExe, so it does not show a console window by default.
- Exceptions are written to the console stream; run it from a terminal if you want to observe logs.

## Use as a library

Reference the project and invoke the clear operation with your desired time window:
```
csharp
// C#
using ClearNotifications;

var notifications = new Notifications();
notifications.ClearNotifications(TimeSpan.FromHours(1)); // Clear apps inactive for > 1 hour
```
## Scheduling (recommended)

To simulate a TTL-like behavior, schedule this tool to run periodically (for example, every 30 minutes or hourly), and choose a cutoff time that matches the “TTL” you want.

### Option A: Task Scheduler (GUI)

1. Open Task Scheduler.
2. Create Task…
3. General:
   - Name: ClearNotifications
   - Run only when user is logged on (or as needed).
4. Triggers:
   - New… Begin the task: On a schedule, Daily, Repeat task every: 30 minutes (or your preference), for a duration of: Indefinitely.
5. Actions:
   - New… Action: Start a program
   - Program/script: C:\Path\To\ClearNotifications.exe
6. Conditions/Settings:
   - Adjust to your needs (e.g., allow to run on battery, stop if running longer than…).

### Option B: Command line
```
powershell
# Create a task that runs every 30 minutes while logged in
$exe = 'C:\Path\To\ClearNotifications.exe'
schtasks /Create /TN "ClearNotifications" /TR "`"$exe`"" /SC MINUTE /MO 30 /RL LIMITED /F
```
Tip:
- If you want different “TTL” behavior at different times (e.g., more aggressive during work hours), create multiple tasks with different schedules and/or arguments (see Configuration below).

## Configuration

- Cutoff time: Adjust the time range passed to the clear operation to suit your needs (e.g., minutes, hours, days).
- Scheduling:
  - Run at logon to tidy up immediately after signing in.
  - Run periodically (e.g., every 30–60 minutes) to maintain a TTL-like experience.

## Limitations and notes

- This removes toast notifications for qualifying apps entirely; it does not selectively remove individual toasts.
- There is no undo once notifications are cleared.
- The tool acts on the current user’s notifications; run it as the user whose notifications you intend to manage.
- Some apps or system components may not behave as expected when clearing history; any errors are logged and then ignored.

## Troubleshooting

- If nothing seems to happen:
  - Ensure you’re on a compatible Windows version.
  - Verify you’re running under the user account whose notifications you want to clear.
  - Run from a terminal to see any error output.
- If you encounter API/WinRT reference issues when integrating into another project:
  - Confirm that the Windows SDK contracts are referenced and that you’re targeting a Windows-specific TFM (e.g., net9.0-windows10.0.26100.0).

## Contributing

Issues and pull requests are welcome. Please include:
- A brief description of the problem and scenario.
- Minimal steps to reproduce (if applicable).

## License

This project is dedicated to the public domain under Creative Commons CC0 1.0 Universal. See the LICENSE file for details.

Note: CC licenses aren’t generally recommended for software; CC0 is used here to approximate a public-domain dedication. If you prefer a code-centric permissive license, consider dual-licensing with MIT or Apache-2.0.

