---
name: winuiex-interop
description: Use WinUIEx WindowMessageMonitor for observing or handling Win32 window messages such as WM_SIZE in a WinUI 3 desktop app.
---

# Work with a window's native messages

Prefer a WinUI event or `WindowManager` property when it already expresses the
behavior. For more low-level control, use `WindowMessageMonitor` directly. 
To observe messages, add the following to a WinUI window subclass. Call
`StartMonitoring` once on its UI thread after initialization.

```csharp
using WinUIEx;
using WinUIEx.Messaging;

private WindowMessageMonitor? _monitor;

private void StartMonitoring()
{
    var monitor = new WindowMessageMonitor(this);
    _monitor = monitor;
    monitor.WindowMessageReceived += OnMessage;
    Closed += (_, _) =>
    {
        monitor.WindowMessageReceived -= OnMessage;
        monitor.Dispose();
        _monitor = null;
    };
}

private void OnMessage(object? sender, WindowMessageEventArgs e)
{
    const uint WM_SIZE = 0x0005;
    if (e.Message.MessageId != WM_SIZE)
        return;
    uint dpi = WindowExtensions.GetDpiForWindow(e.Message.Hwnd);
    System.Diagnostics.Debug.WriteLine($"Window resized at {dpi} DPI");
}
```

