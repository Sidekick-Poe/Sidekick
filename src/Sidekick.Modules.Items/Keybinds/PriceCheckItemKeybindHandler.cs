using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Cache;
using Sidekick.Common.Extensions;
using Sidekick.Common.Platform;
using Sidekick.Common.Settings;
using Sidekick.Common.Settings.Input;
using Sidekick.Common.Ui.Views;
namespace Sidekick.Modules.Items.Keybinds;

public class PriceCheckItemKeybindHandler
(
    IViewLocator viewLocator,
    IClipboardProvider clipboardProvider,
    IProcessProvider processProvider,
    ISettingsService settingsService,
    IScopedCacheProvider scopedCacheProvider,
    IInputProvider input,
    ILogger<PriceCheckItemKeybindHandler> logger
) : KeybindHandler(settingsService, SettingKeys.KeyOpenPriceCheck)
{
    /// <summary>
    /// How long to wait for the game to get the focus back after the overlay closes. The window manager usually hands it
    /// over within a few milliseconds.
    /// </summary>
    private static readonly TimeSpan FocusTimeout = TimeSpan.FromMilliseconds(500);

    private static readonly TimeSpan FocusPollInterval = TimeSpan.FromMilliseconds(20);

    private readonly ISettingsService settingsService = settingsService;

    private int isFocusingGame;

    protected override async Task<List<string?>> GetKeybinds() =>
    [
        await settingsService.GetStringAsync(SettingKeys.KeyOpenPriceCheck)
    ];

    /// <summary>
    /// On Linux and macOS, also valid while the overlay has focus, like after it was moved, so the game doesn't
    /// have to be clicked first.
    /// </summary>
    public override bool IsValid(string _) => processProvider.IsPathOfExileInFocus || (!PlatformOrchestrator.IsWindows && viewLocator.IsFocused(SidekickViewType.Overlay));

    public override async Task Execute(string keybind)
    {
        if (!PlatformOrchestrator.IsWindows && !processProvider.IsPathOfExileInFocus)
        {
            // A second press while the first one waits for the focus would copy into the wrong window.
            if (Interlocked.Exchange(ref isFocusingGame, 1) == 1)
            {
                return;
            }

            try
            {
                if (!await FocusGame())
                {
                    logger.LogWarning("[PriceCheck] The game did not get the focus back after the overlay closed.");
                    return;
                }
            }
            finally
            {
                Interlocked.Exchange(ref isFocusingGame, 0);
            }
        }

        var text = await clipboardProvider.Copy();
        if (text == null)
        {
            // Copy failures on Linux usually come from the setup (like KDE's Remote Control permission), so the page explains them.
            // The key isn't sent on to the game: it already received it, or KDE keeps it from the game on purpose.
            if (PlatformOrchestrator.IsLinux)
            {
                viewLocator.Open(SidekickViewType.Overlay, "/item/copy-failed");
                return;
            }

            await input.PressKey(keybind);
            return;
        }

        scopedCacheProvider.Clear();
        viewLocator.Open(SidekickViewType.Overlay, $"/item/{text.EncodeBase64Url()}");
    }

    /// <summary>
    /// The copy keys go to the focused window, so the overlay closes first and the window manager gives the focus back
    /// to the game.
    /// </summary>
    private async Task<bool> FocusGame()
    {
        viewLocator.Close(SidekickViewType.Overlay);

        var stopwatch = Stopwatch.StartNew();
        while (!processProvider.IsPathOfExileInFocus && stopwatch.Elapsed < FocusTimeout)
        {
            await Task.Delay(FocusPollInterval);
        }

        return processProvider.IsPathOfExileInFocus;
    }
}
