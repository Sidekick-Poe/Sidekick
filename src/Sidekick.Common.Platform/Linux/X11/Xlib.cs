using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Linux.X11;

/// <summary>
/// P/Invoke wrappers for libX11 functions used to follow the active window, read window properties, the held modifiers
/// and the keyboard layout, and mark the overlay window. Window, Atom and KeySym are C longs in Xlib, so they are nint
/// here (Sidekick only runs on 64-bit Linux).
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
internal static class Xlib
{
    private const string LibX11 = "libX11.so.6";

    public const int PropertyNotify = 28;

    public const long PropertyChangeMask = 1L << 22;

    public const uint ShiftMask = HeldModifierKeys.ShiftMask;
    public const uint ControlMask = HeldModifierKeys.ControlMask;
    public const uint Mod1Mask = HeldModifierKeys.Mod1Mask;
    public const uint Mod4Mask = HeldModifierKeys.Mod4Mask;

    public const int PropModeReplace = 0;

    /// <summary>
    /// The predefined ATOM type (XA_ATOM).
    /// </summary>
    public const nint XaAtom = 4;

    /// <summary>
    /// The size of the XEvent union on 64-bit systems.
    /// </summary>
    public const int EventSize = 192;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int ErrorHandler(nint display, nint errorEvent);

    [DllImport(LibX11)]
    public static extern nint XOpenDisplay(nint displayName);

    [DllImport(LibX11)]
    public static extern int XCloseDisplay(nint display);

    [DllImport(LibX11)]
    public static extern nint XDefaultRootWindow(nint display);

    [DllImport(LibX11)]
    public static extern int XConnectionNumber(nint display);

    [DllImport(LibX11)]
    public static extern nint XInternAtom(nint display, string atomName, bool onlyIfExists);

    [DllImport(LibX11)]
    public static extern int XSelectInput(nint display, nint window, nint eventMask);

    [DllImport(LibX11)]
    public static extern int XGetWindowProperty(nint display, nint window, nint property, nint longOffset, nint longLength, bool delete, nint reqType, out nint actualType, out int actualFormat, out nint itemCount, out nint bytesAfter, out nint data);

    [DllImport(LibX11)]
    public static extern int XGetClassHint(nint display, nint window, out XClassHint classHint);

    [DllImport(LibX11)]
    public static extern int XFree(nint data);

    /// <summary>
    /// The predefined WM_TRANSIENT_FOR atom.
    /// </summary>
    public const nint WmTransientForAtom = 68;

    [DllImport(LibX11)]
    public static extern int XSetTransientForHint(nint display, nint window, nint propWindow);

    [DllImport(LibX11)]
    public static extern int XDeleteProperty(nint display, nint window, nint property);

    [DllImport(LibX11)]
    public static extern int XChangeProperty(nint display, nint window, nint property, nint type, int format, int mode, nint[] data, int elementCount);

    [DllImport(LibX11)]
    public static extern bool XQueryPointer(nint display, nint window, out nint rootReturn, out nint childReturn, out int rootX, out int rootY, out int windowX, out int windowY, out uint mask);

    [DllImport(LibX11)]
    public static extern nint XkbKeycodeToKeysym(nint display, uint keycode, int group, int level);

    [DllImport(LibX11)]
    public static extern int XPending(nint display);

    [DllImport(LibX11)]
    public static extern int XNextEvent(nint display, nint eventReturn);

    [DllImport(LibX11)]
    public static extern int XSync(nint display, bool discard);

    [DllImport(LibX11)]
    public static extern nint XSetErrorHandler(ErrorHandler? handler);

    [StructLayout(LayoutKind.Sequential)]
    public struct XClassHint
    {
        public nint ResName;
        public nint ResClass;
    }

    /// <summary>
    /// Offsets of the XEvent fields read by Sidekick, on 64-bit systems.
    /// </summary>
    public static class EventOffsets
    {
        public const int Type = 0;
        public const int PropertyAtom = 40;
    }
}
