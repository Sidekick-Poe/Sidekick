using System.Text.Json;
using Avalonia.Controls;
using Sidekick.Avalonia.Controls;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;

namespace Sidekick.Avalonia;

public partial class OverlayWindow : BaseWindow
{
    private const int WIDTH = 768;
    private const int HEIGHT = 600;

    private readonly IInputProvider inputProvider;
    private readonly IOverlayProvider overlayProvider;

    /// <summary>
    /// Set while the window manager keeps the overlay above the game and places it itself, see
    /// <see cref="IOverlayProvider.StackAboveGame"/>. Cleared once the user clicks the overlay.
    /// </summary>
    private bool isPinnedAboveGame;

    public OverlayWindow():base(HEIGHT, WIDTH, "OverlayWindow")
    {
        InitializeComponent();
        Deactivated += OverlayWindow_Deactivated;
        Activated += OverlayWindow_Activated;
        PositionChanged += OverlayWindow_PositionChanged;

        inputProvider = ServiceProvider.GetRequiredService<IInputProvider>();
        inputProvider.OnMouseDown += InputProvider_OnMouseDown;
        overlayProvider = ServiceProvider.GetRequiredService<IOverlayProvider>();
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
            if (IsVisible && !isPinnedAboveGame && overlayProvider.IsGameAboveWindows)
            {
                // The window manager only picks the stacking layer when a window is shown, so the overlay is shown
                // again to come back above the game. It also places a shown window again, so the position is kept.
                var position = Position;
                Hide();
                ShowAboveGame();
                Position = position;
                PlacedPosition = position;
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
    /// Clicking the overlay focuses it, so the game no longer stays above it. It then becomes a normal window again, which
    /// the user can move and resize.
    /// </summary>
    private void OverlayWindow_Activated(object? sender, EventArgs e)
    {
        if (!isPinnedAboveGame)
        {
            return;
        }

        isPinnedAboveGame = false;
        if (TryGetPlatformHandle() is { } handle)
        {
            overlayProvider.StackNormally(handle.Handle, handle.HandleDescriptor);
        }
    }

    /// <summary>
    /// While the window manager keeps the overlay above the game, it places the overlay itself when it is shown and
    /// whenever its size changes, and the user can't move it, so the overlay is moved back to where it was placed.
    /// </summary>
    private void OverlayWindow_PositionChanged(object? sender, PixelPointEventArgs e)
    {
        if (!isPinnedAboveGame || PlacedPosition is not { } position || Position == position)
        {
            return;
        }

        Position = position;
    }

    /// <summary>
    /// Shows the overlay without taking the focus from the game.
    /// </summary>
    private void ShowAboveGame()
    {
        if (TryGetPlatformHandle() is { } handle)
        {
            isPinnedAboveGame = overlayProvider.StackAboveGame(handle.Handle, handle.HandleDescriptor);
        }

        ShowActivated = false;
        Show();
    }

    public override void CloseView()
    {
        Dispatcher.Invoke(() =>
        {
            var hadFocus = IsActive;
            base.CloseView();
            if (hadFocus)
            {
                overlayProvider.ReturnFocusToGame();
            }
        });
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

            var isInside = overlayProvider.IsMousePositionKnown(x, y) ? ContainsScreenPoint(x, y) : IsPointerOver;
            if (isInside)
            {
                return;
            }

            var settingsService = ServiceProvider.GetRequiredService<ISettingsService>();
            if (settingsService.GetBool(SettingKeys.OverlayCloseWithMouse))
            {
                // The click already decides which window gets the focus.
                base.CloseView();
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
