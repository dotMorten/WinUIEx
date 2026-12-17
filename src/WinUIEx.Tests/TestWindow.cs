using System;

namespace WinUIUnitTests;

internal sealed class TestWindow<T> : IDisposable where T : Window, new()
{
    public T Window { get; } = new();
    private bool _closed;

    public TestWindow()
    {
        Window.Closed += (_, _) => _closed = true;
        Window.Activate();
    }

    public void Dispose()
    {
        if (!_closed)
            Window.Close();
    }
}
