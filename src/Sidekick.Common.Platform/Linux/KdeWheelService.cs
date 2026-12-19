using System.Collections.Concurrent;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharpHook.Data;
using SharpHook.Simulation;
using Sidekick.Common.Initialization;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;
using Sidekick.Common.Settings;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Changes the stash tab with Ctrl + wheel over the inventory while the game is in Proton's Wayland mode. KWin never passes
/// the wheel to X11 apps, so XRecord doesn't see it there. This service reads it from the mouse itself, which only works
/// for users who have read access to it in /dev/input. Without that access nothing changes.
/// </summary>
/// <remarks>
/// Follows the settings and the direction of the stash tab handler for the wheel of the global hook, which can only be run
/// by the input provider.
/// </remarks>
[SupportedOSPlatform(PlatformNames.Linux)]
public class KdeWheelService(
    KWinFocusWatcher kwinFocusWatcher,
    LinuxProcessProvider processProvider,
    X11Connection x11,
    ISettingsService settingsService,
    IOptions<SidekickConfiguration> configuration,
    ILogger<KdeWheelService> logger) : IInitializableService
{
    /// <summary>
    /// The devices being read, and the ones Sidekick may not read.
    /// </summary>
    private readonly ConcurrentDictionary<string, bool> devices = new();

    /// <inheritdoc/>
    public Task Initialize()
    {
        // SharpHook's libinput backend sees the wheel itself.
        var skipped = !WaylandSession.IsKde ? "not KDE Wayland"
            : LinuxHookMode.Mode != LinuxMode.XRecord ? "the libinput hook reads the wheel"
            : !configuration.Value.ApplicationType.SupportsKeybinds() ? "the application has no keybinds"
            : null;
        if (skipped != null)
        {
            logger.LogDebug("[KdeWheelService] Skipped: {Reason}.", skipped);
            return Task.CompletedTask;
        }

        kwinFocusWatcher.ActiveWindowChanged += StartReading;
        StartReading();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Runs each time the game gets the focus, so a mouse that was plugged in later is found too.
    /// </summary>
    private void StartReading()
    {
        if (!processProvider.IsWaylandGameInFocus)
        {
            return;
        }

        try
        {
            foreach (var directory in Directory.EnumerateDirectories("/sys/class/input", "event*"))
            {
                var device = Path.Combine("/dev/input", Path.GetFileName(directory));
                if (MouseWheel.IsSupported(File.ReadAllText(Path.Combine(directory, "device/capabilities/rel"))) && devices.TryAdd(device, true))
                {
                    _ = Task.Factory.StartNew(() => Read(device), TaskCreationOptions.LongRunning);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(e, "[KdeWheelService] Could not look for a mouse.");
        }
    }

    /// <summary>
    /// Reading waits for the next event, so after the game lost the focus it stops when the mouse moves.
    /// </summary>
    private void Read(string device)
    {
        try
        {
            using var stream = new FileStream(device, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize: 0);
            logger.LogDebug("[KdeWheelService] Reading the wheel of {Device}.", device);

            // Not the input provider, which can't send keys for the wheel and for a hotkey at the same time.
            using var simulator = EventSimulator.Create("Sidekick");
            var events = new byte[MouseWheel.EventSize * 64];
            while (processProvider.IsWaylandGameInFocus)
            {
                var clicks = MouseWheel.GetClicks(events.AsSpan(0, stream.Read(events)));
                if (clicks != 0)
                {
                    ChangeTab(simulator, clicks);
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Stays in the list, so this is only logged once.
            logger.LogInformation("[KdeWheelService] No access to {Device}, its wheel can't change stash tabs in Proton's Wayland mode.", device);
            return;
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "[KdeWheelService] Stopped reading {Device}.", device);
        }

        devices.TryRemove(device, out _);
    }

    private void ChangeTab(IEventSimulator simulator, int clicks)
    {
        try
        {
            if (!processProvider.IsWaylandGameInFocus
                || !kwinFocusWatcher.IsCursorOverInventory
                || x11.GetHeldModifiers() != Xlib.ControlMask
                || !settingsService.GetBool(SettingKeys.MouseWheelNavigateStash))
            {
                return;
            }

            var isLeft = clicks > 0 != settingsService.GetBool(SettingKeys.MouseWheelNavigateStashReverse);
            var key = isLeft ? KeyCode.VcLeft : KeyCode.VcRight;
            for (var i = 0; i < Math.Abs(clicks); i++)
            {
                logger.LogDebug("[KdeWheelService] Sending {Key}.", isLeft ? "Left" : "Right");
                simulator.SimulateKeyPress(key);
                simulator.SimulateKeyRelease(key);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "[KdeWheelService] Could not change the stash tab.");
        }
    }
}
