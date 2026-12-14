using System.Diagnostics;
using Sidekick.Common.Platform.Linux.Wayland;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Opens files, folders and URLs with the desktop's default program through xdg-open.
/// The AppImage points LD_LIBRARY_PATH and similar variables at its bundled libraries, which are older than the system's,
/// so a browser or file manager started with them crashes before it shows a window. xdg-open is started directly,
/// because .NET's shell execute can't change the environment of the program it starts.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so <see cref="RemoveAppImageVariables"/> can be tested on the Windows CI.
/// </remarks>
public static class XdgOpen
{
    /// <summary>
    /// Variables the AppImage runtime and its GTK hook set for Sidekick only. The hook overwrites GDK_BACKEND and GTK_THEME,
    /// so the user's own values are already lost, and passing them on would force the opened program to X11 and Adwaita.
    /// </summary>
    private static readonly string[] AppImageOnlyVariables = ["APPIMAGE", "ARGV0", "OWD", "GDK_BACKEND", "GTK_THEME"];

    /// <summary>
    /// Opens the target with the default program, from the home folder and with the real WAYLAND_DISPLAY when it is known.
    /// Without xdg-open, falls back to .NET's shell execute, which tries other openers too.
    /// </summary>
    public static void Start(string target)
    {
        if (!PathHelper.IsAvailable("xdg-open"))
        {
            using var _ = Process.Start(new ProcessStartInfo
            {
                FileName = target,
                UseShellExecute = true,
            });
            return;
        }

        var startInfo = new ProcessStartInfo("xdg-open")
        {
            UseShellExecute = false,
            // The AppImage runs from its mount folder, which disappears when Sidekick quits, while the opened program keeps running.
            WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };
        startInfo.ArgumentList.Add(target);

        // Avalonia replaces WAYLAND_DISPLAY with a fake value, see WaylandSession. The web host never reads the real one.
        if (WaylandSession.Display != null)
        {
            startInfo.Environment["WAYLAND_DISPLAY"] = WaylandSession.Display;
        }

        var appDir = Environment.GetEnvironmentVariable("APPDIR");
        if (!string.IsNullOrEmpty(appDir))
        {
            RemoveAppImageVariables(startInfo.Environment, appDir);
        }

        using var process = Process.Start(startInfo);
    }

    /// <summary>
    /// Removes the variables only the AppImage sets, and every path inside the AppImage's folder from the others.
    /// Variables left without paths are dropped. Paths the user had set before the AppImage started are kept.
    /// </summary>
    public static void RemoveAppImageVariables(IDictionary<string, string?> environment, string appDir)
    {
        var root = appDir.TrimEnd('/');
        if (root.Length == 0)
        {
            return;
        }

        foreach (var name in AppImageOnlyVariables)
        {
            environment.Remove(name);
        }

        foreach (var (name, value) in environment.ToList())
        {
            if (string.IsNullOrEmpty(value))
            {
                continue;
            }

            var parts = value.Split(':');
            var kept = parts.Where(part => !IsInside(part, root)).ToArray();
            if (kept.Length == parts.Length)
            {
                continue;
            }

            if (kept.All(string.IsNullOrEmpty))
            {
                environment.Remove(name);
            }
            else
            {
                environment[name] = string.Join(':', kept);
            }
        }
    }

    private static bool IsInside(string path, string root) => path == root || path.StartsWith(root + "/", StringComparison.Ordinal);
}
