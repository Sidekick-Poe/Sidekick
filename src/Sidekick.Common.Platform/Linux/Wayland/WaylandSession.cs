namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// Detects a Wayland session on Linux and its desktop. KDE does not sync copies made in native Wayland windows (like a
/// game running in Proton's Wayland mode) to the X11 clipboard that xsel reads, so Sidekick reads the Wayland clipboard
/// there. GNOME syncs them, and its wl-paste has to open a window to read, so GNOME keeps xsel.
/// </summary>
public static class WaylandSession
{
    /// <summary>
    /// Gets the Wayland display saved by <see cref="Initialize"/>, or null outside a Wayland session.
    /// </summary>
    public static string? Display { get; private set; }

    /// <summary>
    /// Gets a value indicating whether Sidekick runs in a Wayland session, even when Sidekick itself draws its windows
    /// through XWayland.
    /// </summary>
    public static bool IsActive => Display != null;

    /// <summary>
    /// Gets a value indicating whether the Wayland session runs the KDE Plasma desktop.
    /// </summary>
    public static bool IsKde { get; private set; }

    /// <summary>
    /// Saves the Wayland display and the desktop. Must run before Avalonia starts: its X11 backend replaces WAYLAND_DISPLAY
    /// with a fake display so GTK does not use Wayland, and wl-clipboard inherits that fake value.
    /// </summary>
    public static void Initialize()
    {
        var runtimeDirectory = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
        var display = FindDisplay(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"), runtimeDirectory);
        (Display, IsKde) = Detect(OperatingSystem.IsLinux(), display, Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP"));
    }

    /// <summary>
    /// Decides the Wayland display and whether it runs KDE, from the values <see cref="Initialize"/> reads. Kept apart so
    /// the tests can run it on the Windows CI.
    /// </summary>
    /// <param name="isLinux">Whether the app runs on Linux.</param>
    /// <param name="display">The display from <see cref="FindDisplay"/>.</param>
    /// <param name="desktops">The value of XDG_CURRENT_DESKTOP, which can list several names separated by colons.</param>
    public static (string? Display, bool IsKde) Detect(bool isLinux, string? display, string? desktops)
    {
        var usable = isLinux && !string.IsNullOrEmpty(display) ? display : null;
        var names = desktops?.Split(':') ?? [];
        return (usable, usable != null && names.Contains("KDE", StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Returns the given display. When that is the path of a socket that doesn't exist, returns the first display in the
    /// runtime directory instead, or null when there is none. The in-app update starts the new version with the fake
    /// display Avalonia gave the old one.
    /// </summary>
    public static string? FindDisplay(string? display, string? runtimeDirectory)
    {
        if (!Path.IsPathRooted(display) || File.Exists(display))
        {
            return display;
        }

        if (!Directory.Exists(runtimeDirectory))
        {
            return null;
        }

        // The default options skip a directory that can't be read instead of throwing, which would stop Sidekick from starting.
        var socket = Directory.EnumerateFiles(runtimeDirectory, "wayland-*", new EnumerationOptions())
            .Where(path => !path.EndsWith(".lock", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .FirstOrDefault();
        return Path.GetFileName(socket);
    }
}
