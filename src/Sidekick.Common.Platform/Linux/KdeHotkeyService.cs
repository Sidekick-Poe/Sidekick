using System.Runtime.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharpHook.Data;
using Sidekick.Common.Initialization;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;
using Sidekick.Common.Settings.Input;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Keeps the hotkeys from the game on KDE Wayland while the game has focus, so Ctrl+D doesn't also move the character.
/// The global hook can only watch keys, so the hotkeys become KDE global shortcuts. XRecord doesn't see those anymore, so
/// this service runs their handlers. Does nothing on other desktops, where the hotkeys also reach the game.
/// </summary>
/// <remarks>
/// Known limit with WASD movement: when Ctrl is held first, D is the hotkey, so the character doesn't walk until D is
/// pressed again without Ctrl. The same goes for Alt+W. A hotkey without W, A, S or D avoids it.
/// </remarks>
[SupportedOSPlatform(PlatformNames.Linux)]
public class KdeHotkeyService(
    KdeShortcuts shortcuts,
    KWinFocusWatcher kwinFocusWatcher,
    X11Connection x11,
    LinuxOverlayProvider overlayProvider,
    IInputProvider inputProvider,
    IServiceProvider serviceProvider,
    IOptions<SidekickConfiguration> configuration,
    IInterprocessService interprocessService,
    ILogger<KdeHotkeyService> logger) : IInitializableService
{
    private List<KeybindHandler> handlers = [];

    /// <summary>
    /// SharpHook's libinput backend still sees the keys KDE blocks and runs the hotkeys itself. XRecord doesn't.
    /// </summary>
    private bool hookSeesBlockedKeys;

    private int isRunning;

    /// <inheritdoc/>
    public async Task Initialize()
    {
        // A second Sidekick is about to exit. Its shortcuts would have the first one's names, so closing it from the tray
        // would release the first one's blocked hotkeys.
        if (!WaylandSession.IsKde || interprocessService.IsAlreadyRunning())
        {
            return;
        }

        try
        {
            handlers = configuration.Value.InputHandlers.Select(serviceProvider.GetRequiredService).OfType<KeybindHandler>().ToList();
            hookSeesBlockedKeys = LinuxHookMode.Mode != LinuxMode.XRecord;
            await shortcuts.ConnectAsync(hotkey => _ = Task.Run(() => OnPressedAsync(hotkey)));
            kwinFocusWatcher.ActiveWindowChanged += () => _ = UpdateAsync();
            await UpdateAsync();
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "[KdeHotkeyService] KDE's global shortcuts are not available, the hotkeys also reach the game.");
        }
    }

    private async Task UpdateAsync()
    {
        try
        {
            await shortcuts.SetAsync(GetKeys);
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "[KdeHotkeyService] Could not update the blocked hotkeys.");
        }
    }

    /// <summary>
    /// None unless the game has focus. Only the hotkeys in use right now, so the key of a feature that is turned off still
    /// reaches the game.
    /// </summary>
    private Dictionary<int, string> GetKeys()
    {
        var keys = new Dictionary<int, string>();
        var window = kwinFocusWatcher.ActiveWindow;
        if (window == null || !GameWindowMatcher.IsGame(window.WindowClass, null, window.Title))
        {
            return keys;
        }

        foreach (var hotkey in handlers.SelectMany(handler => handler.Keybinds.OfType<string>().Where(handler.IsValid)))
        {
            // Space would only close an overlay the user can't see when the game covers it, so the game keeps the key then.
            if (QtKeys.FromHotkey(hotkey, x11.GetKeySymbol) is { } key && !(key == QtKeys.Space && overlayProvider.IsBelowGame))
            {
                keys.TryAdd(key, hotkey);
            }
        }

        return keys;
    }

    private async Task OnPressedAsync(string hotkey)
    {
        try
        {
            var validHandlers = handlers.Where(handler => handler.Keybinds.Contains(hotkey) && handler.IsValid(hotkey)).ToList();
            if (validHandlers.Count == 0)
            {
                // Out of use since the last update, like the close key when the overlay just closed. Gives it back to the game.
                await UpdateAsync();
                return;
            }

            if (hookSeesBlockedKeys || Interlocked.Exchange(ref isRunning, 1) == 1)
            {
                return;
            }

            try
            {
                inputProvider.Disable();
                foreach (var handler in validHandlers)
                {
                    logger.LogDebug("[KdeHotkeyService] Executing keybind handler for {Hotkey}.", hotkey);
                    await handler.Execute(hotkey);
                }
            }
            finally
            {
                inputProvider.Enable();
                Interlocked.Exchange(ref isRunning, 0);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "[KdeHotkeyService] Unhandled exception for {Hotkey}.", hotkey);
        }
    }
}
