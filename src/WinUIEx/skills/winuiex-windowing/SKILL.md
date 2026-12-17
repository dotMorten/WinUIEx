---
name: winuiex-windowing
description: Use WinUIEx WindowManager or WindowExtensions to center, resize, constrain or keep a WinUI 3 window on top, or track presenter and window state. For restoring placement across launches use winuiex-persistence.
---

# Configure a WinUI 3 window

Keep the existing `Microsoft.UI.Xaml.Window`:

- For a one-time operation, import `WinUIEx` and use extension methods. See `winuiex-windowextensions` for the method list.
- For constraints, presenter settings and state events, use `WindowManager.Get(window)`.
  No custom base class or XAML changes are needed. This will always return the same WindowManager instance for that window.

```csharp
using WinUIEx;

static void Configure(Microsoft.UI.Xaml.Window window)
{
    var manager = WindowManager.Get(window);
    manager.MinWidth = 480;
    manager.MinHeight = 320;
    manager.IsAlwaysOnTop = true;
    window.CenterOnScreen(width: 900, height: 600);
}
```

Run on the window's UI thread after construction.

For minimize/maximize changes, subscribe once to `manager.WindowStateChanged`
and use the supplied `WindowState`. Check the active presenter before applying
overlapped-window features. Use `window.AppWindow` directly for native features
such as `IsShownInSwitchers` rather than obsolete wrappers.
