---
name: winuiex-numberbox
description: Edit and bind integer or decimal values with WinUIEx NumberBoxInt32, NumberBoxDecimal and NumberBox<T>. Use for nullable numeric input, precision, formatting, range validation and stepping rather than the built-in double NumberBox.
---

# Use typed numeric input

Equivalent to WinUI's own `Microsoft.UI.Xaml.Controls.NumberBox`, but strongly
typed for integers or decimals.
Choose `WinUIEx.NumberBoxInt32` for whole numbers and `WinUIEx.NumberBoxDecimal`
for decimal values. Use the concrete types in XAML, not the abstract generic
base `WinUIEx.NumberBox<T>`.

Declare `xmlns:ex="using:WinUIEx"` on the page. For a page with a `VM` property
and a writable `int? Quantity` on the view model:

```xml
<ex:NumberBoxInt32 Header="Quantity" AllowNull="True"
                   Minimum="0" Maximum="100" SmallChange="1"
                   Value="{x:Bind VM.Quantity, Mode=TwoWay}" />
```

`Value` is `T?`. Use `AllowNull="False"` when the target cannot accept null.
Bind the numeric `Value`, not the formatted `Text`. For decimal limits and
steps use C# decimal literals or `x:Bind` to typed properties rather than
decimal literals in XAML:

```csharp
var price = new WinUIEx.NumberBoxDecimal
{
    Header = "Price",
    AllowNull = false,
    Minimum = 0m,
    Maximum = 1000m,
    SmallChange = 0.01m,
    AcceptsExpression = false,
    Value = 12.50m
};
```

Keep `AcceptsExpression` off when decimal precision matters: expression
calculations use double precision. Choose a `NumberFormatter` appropriate
to the locale and displayed precision. Use `ValueChanged` for committed
numeric changes, not as a per-keystroke text event.

Test clearing, a regional decimal separator, stepping at both bounds and
out-of-range input. Check the bound value as well as what the control displays.
