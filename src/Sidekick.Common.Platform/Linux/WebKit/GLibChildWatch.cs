using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Linux.WebKit;

/// <summary>
/// Lets .NET notice when a program it started, like wl-paste or xsel, has ended. Linux reports that with a signal
/// (SIGCHLD), which has one handler per process. GLib before 2.74, which the AppImage includes, puts its own handler in
/// place of .NET's when WebKitGTK starts a web process, and the system default after the last one ended. .NET doesn't
/// install its handler again, so every copy timed out until Sidekick was restarted.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
internal static class GLibChildWatch
{
    private const string LibGLib = "libglib-2.0.so.0";

    /// <summary>
    /// Makes GLib install its handler now and keep it. .NET installs its own on top when it starts its first program and
    /// passes the signal on to GLib, so this must run before that.
    /// </summary>
    public static void Start()
    {
        // Sidekick tells the user about missing libraries later, so a missing GLib must not stop it here.
        if (!NativeLibrary.TryLoad(LibGLib, out _)) return;

        // GLib keeps its handler as long as a watch exists, so this one is never freed. It watches Sidekick itself, which
        // is never its own child, so it can't take the exit of a program .NET waits for. Older GLib versions log one
        // ECHILD warning about that.
        g_child_watch_source_new(Environment.ProcessId);
    }

    [DllImport(LibGLib)]
    private static extern nint g_child_watch_source_new(int pid);
}
