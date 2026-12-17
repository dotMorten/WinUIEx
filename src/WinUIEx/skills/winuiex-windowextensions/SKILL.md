---
name: winuiex-windowextensions
description: Look up WinUIEx.WindowExtensions methods and overloads for a WinUI 3 Window. Use for positioning, DPI, visibility, presenter flags, icons, title bar colors, HWND conversion, native styles, opacity, regions, and window-owned dialogs or file pickers.
---

# WindowExtensions method reference

Import `WinUIEx` and call the methods on a `Microsoft.UI.Xaml.Window` on its
UI thread. No custom window class is needed. For persistent constraints or
state change events, use `WindowManager.Get(window)` instead.

```csharp
using System;
using WinUIEx;

static void ConfigureToolWindow(Microsoft.UI.Xaml.Window window)
{
    window.CenterOnScreen(width: 640, height: 480);
    if (window.AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter)
    {
        window.SetIsMaximizable(false);
        window.SetIsAlwaysOnTop(true);
    }
}
```

The signatures below omit the `window` receiver. Return types are shown for
methods that return a value.

## Position, size and DPI

| Method | Behavior |
| --- | --- |
| `CenterOnScreen(double? width = null, double? height = null)` | Center on the current monitor. Omit a dimension to keep it. |
| `Move(int x, int y)` | Move without resizing. |
| `MoveAndResize(double x, double y, double width, double height)` | Set position and size together. |
| `SetWindowSize(double width, double height)` | Resize without moving. |
| `uint GetDpiForWindow()` | Read the window's current DPI. |

Use screen pixels for `x` and `y`, but device-independent pixels for `width`
and `height`. Do not scale the dimensions yourself. Check positioning at
non-default display scaling.

## Visibility and presenter

- `bool Show()` and `bool Hide()` return the **previous** visibility, not a
  success flag. `Hide()` does not close the window.
- `bool SetForegroundWindow()` requests foreground activation.
- `SetWindowPresenter(Microsoft.UI.Windowing.AppWindowPresenterKind kind)`
  switches the presenter.

The methods below require an `OverlappedPresenter`. With another presenter,
the getters return `false` and the setters and state commands throw
`NotSupportedException`.

| Task | Methods |
| --- | --- |
| Change window state | `Minimize()`, `Maximize()`, `Restore()` |
| Keep above other windows | `bool GetIsAlwaysOnTop()`, `SetIsAlwaysOnTop(bool enable)` |
| Allow resizing | `bool GetIsResizable()`, `SetIsResizable(bool enable)` |
| Allow maximizing | `bool GetIsMaximizable()`, `SetIsMaximizable(bool enable)` |
| Allow minimizing | `bool GetIsMinimizable()`, `SetIsMinimizable(bool enable)` |

## Appearance and native styles

- `SetIcon(string iconPath)` or `SetIcon(Microsoft.UI.IconId iconId)`
- `SetTitleBarBackgroundColors(Windows.UI.Color color)` sets title bar and
  button backgrounds where customization is supported.
- `SetWindowOpacity(byte alpha)` uses 0 for transparent and 255 for opaque.
- `SetRegion(WinUIEx.Region? region)` clips the window. Pass `null` to reset.

Use the toggle methods to change individual flags without replacing the
entire style. The Boolean comes **before** the flag.

| Style | Read | Replace | Toggle |
| --- | --- | --- | --- |
| Standard | `WindowStyle GetWindowStyle()` | `SetWindowStyle(WindowStyle newStyle)` | `ToggleWindowStyle(bool visible, WindowStyle style)` |
| Extended | `ExtendedWindowStyle GetExtendedWindowStyle()` | `SetExtendedWindowStyle(ExtendedWindowStyle newStyle)` | `ToggleExtendedWindowStyle(bool visible, ExtendedWindowStyle style)` |

## Handles and window IDs

- `window.GetWindowHandle()` returns an `IntPtr` (HWND).
- `windowId.GetWindowHandle()` is the overload for `Microsoft.UI.WindowId`.
- `WindowExtensions.GetAppWindowFromWindowHandle(IntPtr hwnd)` returns a
  `Microsoft.UI.Windowing.AppWindow`. This is a static method, not an extension
  on `IntPtr`. If you already have a WinUI window, use `window.AppWindow`.

## Dialogs and pickers

These factories initialize the owner HWND. They do not display the UI.
Call them on the window that initiated the action, especially in multi-window apps.

| Method | Returns |
| --- | --- |
| `CreateMessageDialog(string content, string title = "")` | `Windows.UI.Popups.MessageDialog` |
| `CreateOpenFilePicker()` | `Windows.Storage.Pickers.FileOpenPicker` |
| `CreateSaveFilePicker()` | `Windows.Storage.Pickers.FileSavePicker` |
| `CreateFolderPicker()` | `Windows.Storage.Pickers.FolderPicker` |

```csharp
// In an async method with the imports above and a WinUI Window named window:
var picker = window.CreateOpenFilePicker();
picker.FileTypeFilter.Add(".txt");
var file = await picker.PickSingleFileAsync();
if (file is null)
    return; // The user canceled.
```

## Obsolete methods

When updating older code, replace `GetAppWindow()` with `window.AppWindow`,
`SetIsShownInSwitchers(bool enable)` with `window.AppWindow.IsShownInSwitchers = enable`,
and `SetTaskBarIcon(Icon? icon)` with `window.AppWindow.SetTaskbarIcon(...)`
using a supported path or icon ID.

## Working with an HWND

If you have a native window handle (`IntPtr`) instead of a WinUI `Window`,
the sibling class `WinUIEx.HwndExtensions` offers similar methods. Pass the
handle as the first argument, for example `HwndExtensions.CenterOnScreen(hwnd)`
or `HwndExtensions.GetDpiForWindow(hwnd)`.
