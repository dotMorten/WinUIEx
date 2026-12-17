---
name: winuiex-persistence
description: Remember WinUIEx window size, position and state across launches. Use when configuring PersistenceId or PersistenceStorage, restoring placement for multiple windows, or troubleshooting unpackaged apps and monitor changes.
---

# Restore window placement

Set a stable, nonempty `PersistenceId` **before the first activation**.
Use a different key for each logical window, not a generated ID, localized
title or creation order. Set the ID through the window's `WindowManager`.

```csharp
using WinUIEx;

// Keep the window in the app's usual field; call before any other Activate().
static void OpenWindow(Microsoft.UI.Xaml.Window window, string placementKey)
{
    WindowManager.Get(window).PersistenceId = placementKey;
    window.Activate();
}
```

Packaged apps can use the default application settings. For unpackaged apps,
set `WindowManager.PersistenceStorage` once at startup, before creating windows:

```csharp
// settings implements IDictionary<string, object> and persists string writes.
WinUIEx.WindowManager.PersistenceStorage = settings;
```

Load existing entries before startup. Use a durable dictionary implementation
or flush changes after the manager has saved placement on close. A new in-memory
dictionary on each launch is not persistence. Treat the stored values as opaque.
Do not replace this process-wide store when opening a second window.

Move and resize a window, close it normally and relaunch with the same key
and monitor layout. If placement resets, check activation order, storage writes
and later calls to `CenterOnScreen` or `MoveAndResize`. A changed monitor layout
can prevent restoration; don't force old coordinates onto a disconnected display.
