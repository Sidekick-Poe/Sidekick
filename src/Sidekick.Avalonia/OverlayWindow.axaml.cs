using System.Runtime.Versioning;
using System.Text.Json;
using Sidekick.Avalonia.Controls;
using Sidekick.Common.Platform;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;
using Sidekick.Common.Settings;

namespace Sidekick.Avalonia;

public partial class OverlayWindow : BaseWindow
{
    private const int WIDTH = 768;
    private const int HEIGHT = 600;

    private readonly IInputProvider inputProvider;

    /// <summary>
    /// Set while the overlay is an on-screen display, see <see cref="StackAboveGame"/>.
    /// </summary>
    private bool isOnScreenDisplay;

    public OverlayWindow():base(HEIGHT, WIDTH, "OverlayWindow")
    {
        InitializeComponent();
        Deactivated += OverlayWindow_Deactivated;
        Activated += OverlayWindow_Activated;

        inputProvider = ServiceProvider.GetRequiredService<IInputProvider>();
        inputProvider.OnMouseDown += InputProvider_OnMouseDown;
    }

    /// <summary>
    /// Price checks need the overlay to open fast, so it is only released after a long break.
    /// </summary>
    protected override TimeSpan? ReleaseDelay => TimeSpan.FromMinutes(15);

    /// <summary>
    /// The game stays focused while the overlay is shown, so the player can keep playing while reading the prices.
    /// Clicking inside the overlay focuses it, for typing in the filters.
    /// </summary>
    public async Task OpenView(string url)
    {
        await Dispatcher.InvokeAsync(async () =>
        {
            if (IsVisible && OperatingSystem.IsLinux() && IsBehindWaylandGame())
            {
                // KWin only picks the stacking layer when a window is shown, so the overlay is shown again as an
                // on-screen display. The window manager places a shown window again, so the position is kept.
                var position = Position;
                Hide();
                ShowAboveGame();
                Position = position;
            }

            if (IsVisible)
            {
                _ = WebView.InvokeScript($"sidekick.app.navigationManager.navigateTo({JsonSerializer.Serialize(url)});");
            }
            else
            {
                ShowAboveGame();
                WebView.Navigate(new Uri(url));
            }

            await NormalizeView();
        });
    }

    /// <summary>
    /// The overlay opens without focus, and KDE keeps a focused fullscreen game above it unless the overlay is one of
    /// the game's dialogs. A game in Proton's Wayland mode has no X11 window to be a dialog of, so the overlay becomes an
    /// on-screen display instead.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    private void StackAboveGame()
    {
        var window = GetX11Window();
        if (window == 0)
        {
            return;
        }

        var processProvider = ServiceProvider.GetRequiredService<LinuxProcessProvider>();
        var x11 = ServiceProvider.GetRequiredService<X11Connection>();
        x11.SetTransientFor(window, processProvider.GameWindow);

        isOnScreenDisplay = processProvider.IsWaylandGameInFocus;
        x11.SetOnScreenDisplay(window, isOnScreenDisplay);
    }

    /// <summary>
    /// Clicking the overlay focuses it, so the game no longer stays above it. It then becomes a normal window again, which
    /// the user can move and resize.
    /// </summary>
    private void OverlayWindow_Activated(object? sender, EventArgs e)
    {
        if (!OperatingSystem.IsLinux() || !isOnScreenDisplay)
        {
            return;
        }

        isOnScreenDisplay = false;
        var window = GetX11Window();
        if (window != 0)
        {
            ServiceProvider.GetRequiredService<X11Connection>().SetOnScreenDisplay(window, false);
        }
    }

    /// <summary>
    /// Shows the overlay without taking the focus from the game.
    /// </summary>
    private void ShowAboveGame()
    {
        if (OperatingSystem.IsLinux())
        {
            StackAboveGame();
        }

        ShowActivated = false;
        Show();
    }

    /// <summary>
    /// After the overlay was clicked, it is a normal window, which a focused fullscreen game covers once it gets the
    /// focus back.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    private bool IsBehindWaylandGame()
    {
        return !isOnScreenDisplay && ServiceProvider.GetRequiredService<LinuxProcessProvider>().IsWaylandGameInFocus;
    }

    [SupportedOSPlatform(PlatformNames.Linux)]
    private nint GetX11Window()
    {
        var handle = TryGetPlatformHandle();
        return handle?.HandleDescriptor == "XID" ? handle.Handle : 0;
    }

    protected override void OnClosed(EventArgs e)
    {
        inputProvider.OnMouseDown -= InputProvider_OnMouseDown;
        base.OnClosed(e);
    }

    private void OverlayWindow_Deactivated(object? sender, EventArgs e)
    {
        if (!IsVisible)
        {
            return;
        }

        var settingsService = ServiceProvider.GetRequiredService<ISettingsService>();
        if (settingsService.GetBool(SettingKeys.OverlayCloseWithMouse))
        {
            CloseView();
        }
    }

    /// <summary>
    /// Closes the overlay on a click outside it. The Deactivated event only covers an overlay the user clicked into, since
    /// the game keeps the focus until then.
    /// </summary>
    private void InputProvider_OnMouseDown(int x, int y)
    {
        Dispatcher.Post(() =>
        {
            if (!IsVisible)
            {
                return;
            }

            // On Wayland, the global hook has no mouse position and reports clicks at 0, 0.
            var isInside = OperatingSystem.IsLinux() && WaylandSession.IsActive && x == 0 && y == 0 ? IsPointerOver : ContainsScreenPoint(x, y);
            if (isInside)
            {
                return;
            }

            var settingsService = ServiceProvider.GetRequiredService<ISettingsService>();
            if (settingsService.GetBool(SettingKeys.OverlayCloseWithMouse))
            {
                CloseView();
            }
        });
    }

    /// <summary>
    /// Position is in screen pixels already, while sizes are in device independent units, so they are scaled to match
    /// the mouse position from the global hook.
    /// </summary>
    private bool ContainsScreenPoint(int x, int y)
    {
        var size = FrameSize ?? ClientSize;
        var right = Position.X + size.Width * DesktopScaling;
        var bottom = Position.Y + size.Height * DesktopScaling;

        return x >= Position.X && x < right && y >= Position.Y && y < bottom;
    }
}
