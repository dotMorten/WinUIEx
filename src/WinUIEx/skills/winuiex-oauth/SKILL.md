---
name: winuiex-oauth
description: Integrate WinUIEx.WebAuthenticator for browser OAuth sign-in in Windows desktop apps. Use for custom URI callbacks, packaged or unpackaged protocol activation, missing redirects, cancellation, or a second window opening after sign-in.
---

# Route OAuth callbacks before creating UI

1. Pick a custom callback URI supported by the provider, not an HTTP(S) callback.
   Register the full URI with the provider and use that same redirect in the
   authorization request. Windows registers the scheme only: `exampleapp`
   for `exampleapp://signin/`. Replace this example with an app-specific scheme.
2. For MSIX, add a Protocol declaration to the app's `Package.appxmanifest`.
   For unpackaged apps, register the scheme before sign-in using
   `Microsoft.Windows.AppLifecycle.ActivationRegistrationManager.RegisterForProtocolActivation`.
   If registration is temporary, unregister it in `finally` only if this flow owns it.
3. Put the redirect check at the very start of the existing `App` constructor,
   before initialization, a splash screen or creating a window:

```csharp
public App()
{
    if (WinUIEx.WebAuthenticator.CheckOAuthRedirectionActivation())
        return;
    InitializeComponent();
}
```

With an existing custom `Main` method (preferred approach), check there instead before the App instance gets created. Use
`CheckOAuthRedirectionActivation(skipShutDownOnActivation: true)` and return
from `Main` when it returns true. Keep the normal startup path for other activations.

```csharp
// Inside an async method; authorizeUri includes the provider's required parameters.
var result = await WinUIEx.WebAuthenticator.AuthenticateAsync(
    authorizeUri, new System.Uri("exampleapp://signin/"), cancellationToken);
if (result.Properties.TryGetValue("error", out var error))
    throw new System.InvalidOperationException("The provider declined authorization.");
```

Use the provider's expected response type. For an authorization code flow,
check `result.Properties` for `code`; the browser handoff does not exchange
that code for tokens. Preserve the provider's state round-trip and PKCE flow.
Do not embed client secrets or log callback URLs, codes or tokens.

Handle `OperationCanceledException` separately from provider errors. Verify a
callback resumes the original request without another main window. If it never
returns, check the startup order, scheme registration and exact redirect URI first.
