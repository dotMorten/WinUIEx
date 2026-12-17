---
name: winuiex
description: Choose WinUIEx APIs for a C# WinUI 3 desktop app when the request is broad or spans multiple WinUIEx features. For a single known task, use the matching feature skill directly. Not for generic XAML layout or unrelated Windows frameworks.
---

# Choose a WinUIEx feature

Read only the relevant guide below; the names identify sibling skills, not additional packages.

| Task | Skill | Start with |
| --- | --- | --- |
| Center, size, constrain or manage a window in general | `winuiex-windowing` | `WindowManager.Get(window)` |
| Look up window extension methods, styles, dialogs or pickers | `winuiex-windowextensions` | `using WinUIEx;` |
| Restore window placement across launches | `winuiex-persistence` | `PersistenceId` before first activation |
| Add a tray icon or hide to tray | `winuiex-trayicon` | `IsVisibleInTray` or standalone `TrayIcon` |
| OAuth sign in through the browser | `winuiex-oauth` | `WebAuthenticator` startup check |
| Inspect native Windows messages | `winuiex-interop` | `WindowMessageMonitor` |
| Show an image or loading window at startup | `winuiex-splashscreen` | `SimpleSplashScreen` or `SplashScreen` |
| Bind integers or decimals in a numberbox | `winuiex-numberbox` | `NumberBoxInt32` or `NumberBoxDecimal` |

For example, keep an existing `Microsoft.UI.Xaml.Window` and configure it
on the UI thread without changing the window's base class:

```csharp
using WinUIEx;

// --- 
    Microsoft.UI.Xaml.Window window = new Microsoft.UI.Xaml.Window();
    var manager = WindowManager.Get(window);
    manager.MinWidth = 480;
    manager.PersistenceId = "MainWindow";

```

