using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Debugging;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Finds out whether the game or Sidekick has focus. On KDE Wayland, KWin reports the focused window, which also covers
/// a game in Proton's Wayland mode. Elsewhere, the active X11 window is used: Path of Exile runs under Proton as an X11
/// window (through XWayland on Wayland sessions).
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxProcessProvider(X11Connection x11, KWinFocusWatcher kwinFocusWatcher, IInterprocessService interprocessService, DebugService debugService, ILogger<LinuxProcessProvider> logger) : IProcessProvider
{
    private readonly Lock sync = new();

    private volatile bool isGameActive;

    private volatile bool isSidekickActive;

    private volatile bool isWaylandGameActive;

    private volatile bool isSecondInstance;

    /// <summary>
    /// Gets the game's X11 window while it has focus, or 0. A game in Proton's Wayland mode has no X11 window.
    /// </summary>
    public nint GameWindow { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the game has focus as a native Wayland window, in Proton's Wayland mode.
    /// </summary>
    public bool IsWaylandGameInFocus => isWaylandGameActive;

    public string? ClientLogPath
    {
        get
        {
            return null;
        }
    }

    public async Task Initialize()
    {
        // This Sidekick shows the "already running" dialog and exits. Until then, it must not replace the first one's
        // KWin script, which has a fixed name, or run hotkeys next to it.
        if (interprocessService.IsAlreadyRunning())
        {
            isSecondInstance = true;
            logger.LogInformation("[ProcessProvider] Another Sidekick is already running, so this one follows no window.");
            return;
        }

        // The hook mode is picked in PlatformOrchestrator.Initialize, before there is a logger.
        if (LinuxHookMode.IsLibinputUnusable)
        {
            logger.LogWarning("[ProcessProvider] {Variable}=libinput needs read access to a keyboard in /dev/input and write access to /dev/uinput, so Sidekick uses XRecord, as without the variable.", LinuxHookMode.EnvironmentVariable);
        }

        x11.ActiveWindowChanged += OnActiveWindowChanged;
        kwinFocusWatcher.ActiveWindowChanged += UpdateFocus;
        x11.Start();
        await kwinFocusWatcher.StartAsync();
        UpdateFocus();
    }

    /// <summary>
    /// Without X11 or KWin, Sidekick can't tell which window has focus, so it assumes the game does to keep the hotkeys
    /// working. A second Sidekick, which is about to exit, never sees the game.
    /// </summary>
    public bool IsPathOfExileInFocus
    {
        get
        {
            if (isSecondInstance)
            {
                return false;
            }

            if (debugService.HotkeysInAnyWindow || (!x11.IsAvailable && kwinFocusWatcher.ActiveWindow == null))
            {
                return true;
            }

            return isGameActive;
        }
    }

    /// <inheritdoc/>
    public bool IsSidekickInFocus
    {
        get
        {
            if (isSecondInstance)
            {
                return false;
            }

            if (!x11.IsAvailable && kwinFocusWatcher.ActiveWindow == null)
            {
                return true;
            }

            return isSidekickActive;
        }
    }

    private void OnActiveWindowChanged(nint window) => UpdateFocus();

    private void UpdateFocus()
    {
        lock (sync)
        {
            var window = x11.ActiveWindow;
            var gameWindow = window != 0 && IsGameWindow(window) ? window : 0;
            var wasGameActive = isGameActive;
            var previousGameWindow = GameWindow;

            var kwinWindow = kwinFocusWatcher.ActiveWindow;
            if (kwinWindow != null)
            {
                isGameActive = GameWindowMatcher.IsGame(kwinWindow.WindowClass, null, kwinWindow.Title);
                isSidekickActive = kwinWindow.ProcessId == Environment.ProcessId;
                isWaylandGameActive = isGameActive && gameWindow == 0;
            }
            else
            {
                // Without an active X11 window, the game may still have focus, like a native Wayland window.
                isGameActive = window == 0 || gameWindow != 0;
                isSidekickActive = window != 0 && x11.GetWindowProcessId(window) == Environment.ProcessId;
                isWaylandGameActive = false;
            }

            GameWindow = gameWindow;
            if (wasGameActive == isGameActive && previousGameWindow == gameWindow)
            {
                return;
            }

            logger.LogDebug("[ProcessProvider] Path of Exile focused: {Focused}.", isGameActive);
        }
    }

    private bool IsGameWindow(nint window)
    {
        var (name, windowClass) = x11.GetWindowClass(window);
        if (GameWindowMatcher.IsGame(windowClass, name, null))
        {
            return true;
        }

        return GameWindowMatcher.IsGame(null, null, x11.GetWindowTitle(window));
    }
}
