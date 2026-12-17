---
name: winuiex-trayicon
description: Use WinUIEx TrayIcon or WindowManager to add a notification area icon, minimize to tray, close to tray instead of exiting, restore a window, add an Exit menu, or handle registration loss.
---

# Add a tray icon

To show a window's taskbar icon and title in the notification area:

```csharp
WinUIEx.WindowManager.Get(window).IsVisibleInTray = true;
```

Selecting the icon restores a minimized window and brings it forward.
Minimize and Close still behave normally.

For a custom icon, tooltip or click action, use `TrayIcon` **instead**.
Keep it in a field on the `Microsoft.UI.Xaml.Window` subclass and call
`EnableTray` once after initialization. Include `Assets\Status.ico` in the app.

Pass a GUID generated once for this icon and reuse it across launches.
Simultaneous icons need distinct GUIDs. For a temporary icon, use a numeric
ID instead.

```csharp
using WinUIEx;

private TrayIcon? _tray;

private void EnableTray(System.Guid iconId)
{
    _tray = new TrayIcon(iconId, @"Assets\Status.ico", "Status");
    _tray.Selected += (_, _) =>
    {
        if (WindowManager.Get(this).WindowState == WindowState.Minimized)
            this.Restore();
        Activate();
    };
    Closed += (_, _) => _tray.Dispose();
    _tray.IsVisible = true;
}
```

## Minimize to tray

Leave the window minimized, but remove it from the taskbar and Alt+Tab until
the user selects the icon. For a standard overlapped window, add this method
and call `EnableMinimizeToTray(_tray)` at the end of `EnableTray` above.

```csharp
private void EnableMinimizeToTray(TrayIcon icon)
{
    var manager = WindowManager.Get(this);

    void UpdateSwitchers() =>
        AppWindow.IsShownInSwitchers =
            manager.WindowState != WindowState.Minimized || !icon.IsRegistered;

    manager.WindowStateChanged += (_, _) => UpdateSwitchers();
    icon.IsRegisteredChanged += (sender, _) =>
    {
        if (sender.IsVisible)
            UpdateSwitchers();
    };

    UpdateSwitchers();
}
```

`IsVisible` requests an icon; `IsRegistered` tells you whether Windows accepted
it. If registration fails or is lost, the window stays accessible from the
taskbar. Restoring the window through `Selected` also restores its taskbar entry.

## Optional: close to tray

If the user wants Close to minimize instead of quitting, call
`EnableCloseToTray(_tray)` after `EnableMinimizeToTray(_tray)`. Import
`Microsoft.UI.Xaml.Controls` for the menu. In a single-window app, give
the user an explicit **Exit** command that bypasses the close handler.

```csharp
private void EnableCloseToTray(TrayIcon icon)
{
    bool exiting = false;

    AppWindow.Closing += (_, args) =>
    {
        if (exiting || !icon.IsRegistered)
            return;

        args.Cancel = true;
        WindowManager.Get(this).WindowState = WindowState.Minimized;
    };

    icon.ContextMenu += (_, args) =>
    {
        var menu = new MenuFlyout();
        var exit = new MenuFlyoutItem { Text = "Exit" };
        exit.Click += (_, _) =>
        {
            exiting = true;
            Close();
        };
        menu.Items.Add(exit);
        args.Flyout = menu;
    };
}
```
