using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Linux.X11;

/// <summary>
/// Sidekick's own connection to the X11 display (XWayland on Wayland sessions), with a thread for its events. It
/// follows the active window, reads window properties, the held modifiers and the keyboard layout, and marks the overlay
/// window. It knows nothing about the game or hotkeys: <see cref="LinuxProcessProvider"/>,
/// <see cref="LinuxHotkeyBlocker"/>, <see cref="KdeHotkeyService"/> and <see cref="LinuxOverlayProvider"/> decide what to
/// do with it.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public sealed class X11Connection(ILogger<X11Connection> logger) : IDisposable
{
    /// <summary>
    /// The predefined WM_NAME atom, the window title in Latin-1.
    /// </summary>
    private const nint WmNameAtom = 39;

    private const uint KeyModifiers = Xlib.ShiftMask | Xlib.ControlMask | Xlib.Mod1Mask | Xlib.Mod4Mask;

    /// <summary>
    /// Xlib has one error handler per process, shared with Avalonia. Kept in a static field so the delegate is never
    /// collected while Xlib holds it.
    /// </summary>
    private static Xlib.ErrorHandler? errorHandler;

    private static Xlib.ErrorHandler? previousErrorHandler;

    private static X11Connection? errorHandlerOwner;

    private readonly Lock sync = new();

    private readonly int[] wakePipe = [-1, -1];

    private nint display;

    private nint root;

    private nint activeWindowAtom;

    private nint pidAtom;

    private nint netWmNameAtom;

    private nint windowTypeAtom;

    private nint[] onScreenDisplayTypes = [];

    private Thread? thread;

    private volatile bool disposed;

    /// <summary>
    /// Set when the event loop stopped on an error. Nothing reads the wake pipe then, so <see cref="Wake"/> stops
    /// writing to it.
    /// </summary>
    private volatile bool loopStopped;

    /// <summary>
    /// Raised on the connection's thread when another window gets focus, with its id, or 0 when no X11 window has
    /// focus (like a native Wayland window).
    /// </summary>
    public event Action<nint>? ActiveWindowChanged;

    /// <summary>
    /// Gets a value indicating whether Sidekick is connected to an X11 display.
    /// </summary>
    public bool IsAvailable => display != 0;

    /// <summary>
    /// Gets the window that has focus, or 0 when no X11 window has focus.
    /// </summary>
    public nint ActiveWindow { get; private set; }

    /// <summary>
    /// Connects to the X11 display and starts following the active window. Without a display (no X11 or XWayland),
    /// nothing happens and <see cref="IsAvailable"/> stays false.
    /// </summary>
    public void Start()
    {
        lock (sync)
        {
            if (display != 0 || disposed)
            {
                return;
            }

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")))
            {
                logger.LogWarning("[X11] No DISPLAY, the active window can't be followed.");
                return;
            }

            try
            {
                display = Xlib.XOpenDisplay(0);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "[X11] libX11 could not be loaded.");
                return;
            }

            if (display == 0)
            {
                logger.LogWarning("[X11] Could not connect to the X11 display.");
                return;
            }

            if (Libc.pipe(wakePipe) != 0)
            {
                logger.LogWarning("[X11] Could not create the wake pipe.");
                Xlib.XCloseDisplay(display);
                display = 0;
                return;
            }

            InstallErrorHandler();

            root = Xlib.XDefaultRootWindow(display);
            activeWindowAtom = Xlib.XInternAtom(display, "_NET_ACTIVE_WINDOW", false);
            pidAtom = Xlib.XInternAtom(display, "_NET_WM_PID", false);
            netWmNameAtom = Xlib.XInternAtom(display, "_NET_WM_NAME", false);
            windowTypeAtom = Xlib.XInternAtom(display, "_NET_WM_WINDOW_TYPE", false);

            // The normal type follows as the fallback for window managers without on-screen displays.
            onScreenDisplayTypes =
            [
                Xlib.XInternAtom(display, "_KDE_NET_WM_WINDOW_TYPE_ON_SCREEN_DISPLAY", false),
                Xlib.XInternAtom(display, "_NET_WM_WINDOW_TYPE_NORMAL", false),
            ];
            Xlib.XSelectInput(display, root, (nint)Xlib.PropertyChangeMask);
            ActiveWindow = ReadWindowProperty(root, activeWindowAtom);
            Xlib.XSync(display, false);
        }

        thread = new Thread(Run)
        {
            IsBackground = true,
            Name = "X11 connection",
        };
        thread.Start();
        logger.LogInformation("[X11] Following the active window.");
    }

    /// <summary>
    /// Gets the two parts of a window's class (WM_CLASS): the instance name and the class name.
    /// </summary>
    public (string? Name, string? Class) GetWindowClass(nint window)
    {
        lock (sync)
        {
            if (display == 0 || Xlib.XGetClassHint(display, window, out var hint) == 0)
            {
                return (null, null);
            }

            try
            {
                var name = hint.ResName != 0 ? Marshal.PtrToStringAnsi(hint.ResName) : null;
                var windowClass = hint.ResClass != 0 ? Marshal.PtrToStringAnsi(hint.ResClass) : null;
                return (name, windowClass);
            }
            finally
            {
                if (hint.ResName != 0)
                {
                    Xlib.XFree(hint.ResName);
                }

                if (hint.ResClass != 0)
                {
                    Xlib.XFree(hint.ResClass);
                }
            }
        }
    }

    /// <summary>
    /// Gets a window's title.
    /// </summary>
    public string? GetWindowTitle(nint window)
    {
        lock (sync)
        {
            if (display == 0)
            {
                return null;
            }

            return ReadStringProperty(window, netWmNameAtom) ?? ReadStringProperty(window, WmNameAtom);
        }
    }

    /// <summary>
    /// Gets the id of the process that owns a window, or 0 when the window doesn't say.
    /// </summary>
    public long GetWindowProcessId(nint window)
    {
        lock (sync)
        {
            return display == 0 ? 0 : ReadWindowProperty(window, pidAtom);
        }
    }

    /// <summary>
    /// Marks a window as a dialog of another (WM_TRANSIENT_FOR), or removes the mark when <paramref name="parent"/> is 0.
    /// Window managers keep a dialog above its parent window.
    /// </summary>
    public void SetTransientFor(nint window, nint parent)
    {
        lock (sync)
        {
            if (display == 0)
            {
                return;
            }

            if (parent != 0)
            {
                Xlib.XSetTransientForHint(display, window, parent);
            }
            else
            {
                Xlib.XDeleteProperty(display, window, Xlib.WmTransientForAtom);
            }

            Xlib.XSync(display, false);
        }
    }

    /// <summary>
    /// Marks a window as an on-screen display, or removes the mark. KDE keeps on-screen displays above a focused
    /// fullscreen window without giving them the focus, but doesn't let the user move or resize them. KWin also applies
    /// the change to a window that is already shown.
    /// </summary>
    public void SetOnScreenDisplay(nint window, bool onScreenDisplay)
    {
        lock (sync)
        {
            if (display == 0)
            {
                return;
            }

            if (onScreenDisplay)
            {
                Xlib.XChangeProperty(display, window, windowTypeAtom, Xlib.XaAtom, 32, Xlib.PropModeReplace, onScreenDisplayTypes, onScreenDisplayTypes.Length);
            }
            else
            {
                Xlib.XDeleteProperty(display, window, windowTypeAtom);
            }

            Xlib.XSync(display, false);
        }
    }

    /// <summary>
    /// Gets the modifiers (Shift, Ctrl, Alt, Meta) held right now, as X11 modifier masks. XQueryPointer returns the core
    /// modifier state without needing XKB. Without a display it returns 0, so nothing is left out of simulated keys.
    /// </summary>
    public uint GetHeldModifiers()
    {
        uint mask;
        lock (sync)
        {
            if (display == 0)
            {
                return 0;
            }

            Xlib.XQueryPointer(display, root, out _, out _, out _, out _, out _, out _, out mask);
        }

        Wake();
        return mask & KeyModifiers;
    }

    /// <summary>
    /// Gets the symbol a key has in the current keyboard layout, without modifiers, or 0 without a display.
    /// </summary>
    /// <param name="keycode">The X11 keycode, which depends on the place of the key and not on the layout.</param>
    public uint GetKeySymbol(int keycode)
    {
        uint symbol;
        lock (sync)
        {
            if (display == 0)
            {
                return 0;
            }

            // Bits 13 and 14 of the state are the active layout, when the user has more than one.
            Xlib.XQueryPointer(display, root, out _, out _, out _, out _, out _, out _, out var state);
            symbol = (uint)Xlib.XkbKeycodeToKeysym(display, (uint)keycode, (int)(state >> 13) & 3, 0);
        }

        Wake();
        return symbol;
    }

    private void Run()
    {
        var fds = new Libc.PollFd[]
        {
            new()
            {
                Fd = Xlib.XConnectionNumber(display),
                Events = Libc.POLLIN,
            },
            new()
            {
                Fd = wakePipe[0],
                Events = Libc.POLLIN,
            },
        };
        var wakeBuffer = new byte[64];
        var eventBuffer = Marshal.AllocHGlobal(Xlib.EventSize);
        try
        {
            while (!disposed)
            {
                var activeWindowChanged = false;
                lock (sync)
                {
                    while (!disposed && Xlib.XPending(display) > 0)
                    {
                        Xlib.XNextEvent(display, eventBuffer);
                        try
                        {
                            activeWindowChanged |= HandleEvent(eventBuffer);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "[X11] Could not handle an event.");
                        }
                    }
                }

                // Raised outside the lock, since the listeners call back into the connection, and can take their own locks.
                if (activeWindowChanged)
                {
                    RaiseActiveWindowChanged();
                }

                fds[0].Revents = 0;
                fds[1].Revents = 0;
                Libc.poll(fds, 2, -1);
                if ((fds[1].Revents & Libc.POLLIN) != 0)
                {
                    Libc.read(wakePipe[0], wakeBuffer, wakeBuffer.Length);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[X11] The event loop stopped, the active window is no longer followed.");
            loopStopped = true;
        }
        finally
        {
            Marshal.FreeHGlobal(eventBuffer);
        }
    }

    /// <returns>True when the active window changed.</returns>
    private bool HandleEvent(nint xEvent)
    {
        switch (Marshal.ReadInt32(xEvent, Xlib.EventOffsets.Type))
        {
            case Xlib.PropertyNotify:
                if (Marshal.ReadIntPtr(xEvent, Xlib.EventOffsets.PropertyAtom) != activeWindowAtom)
                {
                    return false;
                }

                var window = ReadWindowProperty(root, activeWindowAtom);
                if (window == ActiveWindow)
                {
                    return false;
                }

                ActiveWindow = window;
                return true;

            default:
                return false;
        }
    }

    private void RaiseActiveWindowChanged()
    {
        try
        {
            ActiveWindowChanged?.Invoke(ActiveWindow);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[X11] A listener failed on an active window change.");
        }
    }

    /// <summary>
    /// Reads the first value of a 32-bit property, like a window id or a process id. Xlib returns 32-bit values as C longs.
    /// </summary>
    private nint ReadWindowProperty(nint window, nint property)
    {
        if (Xlib.XGetWindowProperty(display, window, property, 0, 1, false, 0, out _, out var format, out var count, out _, out var data) != 0)
        {
            return 0;
        }

        try
        {
            return format == 32 && count > 0 ? Marshal.ReadIntPtr(data) : 0;
        }
        finally
        {
            if (data != 0)
            {
                Xlib.XFree(data);
            }
        }
    }

    /// <summary>
    /// Reads an 8-bit text property, like a window title.
    /// </summary>
    private string? ReadStringProperty(nint window, nint property)
    {
        if (Xlib.XGetWindowProperty(display, window, property, 0, 256, false, 0, out _, out var format, out var count, out _, out var data) != 0)
        {
            return null;
        }

        try
        {
            return format == 8 && count > 0 ? Marshal.PtrToStringUTF8(data, (int)count) : null;
        }
        finally
        {
            if (data != 0)
            {
                Xlib.XFree(data);
            }
        }
    }

    /// <summary>
    /// Wakes the event loop to read events that a call outside the loop pulled into Xlib's queue. Under the lock, so
    /// Dispose can't close the pipe in between.
    /// </summary>
    private void Wake()
    {
        lock (sync)
        {
            if (wakePipe[1] >= 0 && !loopStopped)
            {
                Libc.write(wakePipe[1], [1], 1);
            }
        }
    }

    /// <summary>
    /// Handles X11 errors on Sidekick's own connection (like a window closed while being read) and passes every other
    /// error to the handler that was there before, Avalonia's.
    /// </summary>
    private void InstallErrorHandler()
    {
        errorHandlerOwner = this;
        errorHandler ??= OnError;
        var previous = Xlib.XSetErrorHandler(errorHandler);
        if (previous != 0 && previousErrorHandler == null)
        {
            previousErrorHandler = Marshal.GetDelegateForFunctionPointer<Xlib.ErrorHandler>(previous);
        }
    }

    private static int OnError(nint errorDisplay, nint errorEvent)
    {
        var owner = errorHandlerOwner;
        if (owner == null || errorDisplay != owner.display)
        {
            return previousErrorHandler?.Invoke(errorDisplay, errorEvent) ?? 0;
        }

        return 0;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        Wake();
        var stopped = thread?.Join(TimeSpan.FromSeconds(1)) ?? true;

        lock (sync)
        {
            // A thread that is still running may use the display, so it stays open until the process exits.
            if (display != 0 && stopped)
            {
                Xlib.XCloseDisplay(display);
                display = 0;
            }

            if (!stopped)
            {
                return;
            }

            foreach (var fd in wakePipe.Where(fd => fd >= 0))
            {
                Libc.close(fd);
            }

            wakePipe[0] = -1;
            wakePipe[1] = -1;
        }
    }
}
