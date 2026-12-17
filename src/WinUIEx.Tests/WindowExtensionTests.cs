namespace WinUIUnitTests;

[TestClass]
[TestCategory(nameof(WinUIEx.WindowExtensions))]
public partial class WindowExtensionTests
{
    [UITestMethod]
    public async Task SetWidth()
    {
        using var scope = new TestWindow<WindowEx>();
        var window = scope.Window;
        var grid = new Grid();
        window.Content = grid;
        await grid.SizeChangedAsync();
        var width = grid.ActualWidth;
        var windowPadding = window.Width - width;
        window.Width = 500;
        await grid.SizeChangedAsync();
        Assert.AreEqual(500, grid.ActualWidth + windowPadding, 0.01, "Width after window resize");
    }

    [UITestMethod]
    public async Task SetHeight()
    {
        using var scope = new TestWindow<WindowEx>();
        var window = scope.Window;
        var grid = new Grid();
        window.Content = grid;
        await grid.LoadAsync();
        var height = grid.ActualHeight;
        var windowPadding = window.Height - height;
        window.Height = 500;
        await grid.SizeChangedAsync();
        Assert.AreEqual(500, grid.ActualHeight + windowPadding, 0.01, "Height after window resize");
    }

    [UITestMethod]
    public void Minimize()
    {
        using var scope = new TestWindow<Window>();
        var window = scope.Window;
        Assert.IsTrue(window.Visible);
        window.Minimize();
        var presenter = window.AppWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter;
        Assert.AreEqual(Microsoft.UI.Windowing.OverlappedPresenterState.Minimized, presenter.State);
        Assert.IsFalse(window.Visible);
        window.Restore();
        Assert.AreEqual(Microsoft.UI.Windowing.OverlappedPresenterState.Restored, presenter.State);
        Assert.IsTrue(window.Visible);
    }

    [UITestMethod]
    public async Task Maximize()
    {
        using var scope = new TestWindow<Window>();
        var window = scope.Window;
        var grid = new Grid();
        window.Content = grid;
        await grid.LoadAsync();
        var size = grid.ActualHeight;
        var presenter = window.AppWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter;
        window.Maximize();
        Assert.AreEqual(Microsoft.UI.Windowing.OverlappedPresenterState.Maximized, presenter.State);
        await grid.SizeChangedAsync();
        Assert.IsTrue(grid.ActualHeight > size, "grid.ActualHeight > size");
        size = grid.ActualHeight;
        window.Restore();
        Assert.AreEqual(Microsoft.UI.Windowing.OverlappedPresenterState.Restored, presenter.State);
        await grid.SizeChangedAsync();
        Assert.IsTrue(grid.ActualHeight < size, "grid.ActualHeight < size");
    }

    [UITestMethod]
    public async Task CompactPresenter()
    {
        using var scope = new TestWindow<WindowEx>();
        var window = scope.Window;
        var grid = new Grid();
        window.Content = grid;
        await grid.LoadAsync();
        var width = window.Bounds.Width;
        var height = window.Bounds.Height;
        window.PresenterKind = Microsoft.UI.Windowing.AppWindowPresenterKind.CompactOverlay;
        await grid.SizeChangedAsync();
        Assert.IsTrue(grid.ActualWidth < width);
        Assert.IsTrue(grid.ActualHeight < height);
    }

    [UITestMethod]
    public async Task FullscreenPresenter()
    {
        using var scope = new TestWindow<WindowEx>();
        var window = scope.Window;
        var grid = new Grid();
        window.Content = grid;
        await grid.LoadAsync();
        var width = window.Bounds.Width;
        var height = window.Bounds.Height;
        window.PresenterKind = Microsoft.UI.Windowing.AppWindowPresenterKind.FullScreen;
        await grid.SizeChangedAsync();
        Assert.IsTrue(grid.ActualWidth > width, "width");
        Assert.IsTrue(grid.ActualHeight > height, "height");
    }
}
