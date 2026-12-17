---
name: winuiex-splashscreen
description: Show a startup image or custom loading window in a WinUIEx app with SimpleSplashScreen or SplashScreen. Use for packaged and unpackaged launch order, missing splash assets, asynchronous initialization and handoff to the main window.
---

# Choose a splash screen by startup stage

For an image before the main UI is ready, keep a `WinUIEx.SimpleSplashScreen`
in startup code. If the app handles OAuth redirects, run the early redirect
check first so a callback-only process does not show UI.

For a packaged app with a manifest splash declaration and matching resources,
use `SimpleSplashScreen.ShowDefaultSplashScreen()`. For an unpackaged app or
an explicit image, deploy the file and pass a filesystem path. For example,
add these members to `App`:

```csharp
private WinUIEx.SimpleSplashScreen? _splash;

private void ShowStartupImage()
{
    var path = System.IO.Path.Combine(System.AppContext.BaseDirectory, "Assets", "Splash.png");
    _splash = WinUIEx.SimpleSplashScreen.ShowSplashScreenImage(path);
}

private void FinishStartup()
{
    _splash?.Dispose();
    _splash = null;
}
```

Call `ShowStartupImage` early (preferably in a custom Main method), before expensive
initialization. Retain the main window, activate it and call `FinishStartup` when 
content is ready. Clean up on failure too. For a fade, use `Hide(TimeSpan.FromMilliseconds(250))`
on the UI thread instead of immediate disposal; allow its timer to finish.

For XAML progress or interactive loading, derive from `WinUIEx.SplashScreen`,
pass the destination window to the base constructor and override
`protected override Task OnLoading()` for asynchronous work. Let the splash
activate the destination on completion; don't open a second main window.

Verify cold launch, the installed asset path and failed initialization.
No splash should remain after handoff. If the default image fails, check the
manifest declaration rather than relying on the process working directory.
