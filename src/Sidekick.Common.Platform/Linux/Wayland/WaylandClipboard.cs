using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Platform.Clipboard;
namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// The clipboard on KDE Wayland, through wl-clipboard. KDE does not sync a copy made in a native Wayland window (like a
/// game in Proton's Wayland mode) to the X11 clipboard that xsel reads. Copies made in X11 windows do reach the Wayland
/// clipboard, so this works for games running through XWayland too.
/// </summary>
public class WaylandClipboard(ILogger<WaylandClipboard> logger) : ISystemClipboard
{
    /// <summary>
    /// Gets a value indicating whether wl-clipboard is installed. It is optional: without it, Sidekick uses xsel, which
    /// works for every game except one running as a native Wayland window on KDE.
    /// </summary>
    public static bool IsInstalled => PathHelper.IsAvailable("wl-paste") && PathHelper.IsAvailable("wl-copy");

    /// <summary>
    /// Gets a value indicating whether Sidekick uses wl-clipboard: on KDE Wayland, when it is installed.
    /// </summary>
    public static bool IsUsed => WaylandSession.IsKde && IsInstalled;

    /// <summary>
    /// How long to wait for wl-paste or wl-copy before giving up, so a stuck command can't block a price check.
    /// Both answer within a few milliseconds.
    /// </summary>
    private static readonly TimeSpan CommandTimeout = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Gets the folder the AppImage runs from, or null outside the AppImage.
    /// </summary>
    internal string? AppDir { get; init; } = Environment.GetEnvironmentVariable("APPDIR");

    /// <summary>
    /// Gets the folder wl-copy and wl-paste are started from, or null to find them on the PATH. Tests use fake ones.
    /// </summary>
    internal string? CommandFolder { get; init; }

    /// <inheritdoc/>
    public async Task<string?> GetText()
    {
        try
        {
            // --type text skips non-text content, like images. wl-paste fails when the clipboard is empty.
            var startInfo = CreateStartInfo("wl-paste", ["--no-newline", "--type", "text"]);
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                return null;
            }

            using var timeout = new CancellationTokenSource(CommandTimeout);
            var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            var error = process.StandardError.ReadToEndAsync(timeout.Token);
            await WaitForExit(process, timeout.Token);

            if (process.ExitCode != 0)
            {
                logger.LogDebug("[Clipboard] wl-paste returned no text (exit code {ExitCode}): {Error}", process.ExitCode, (await error).Trim());
                return null;
            }

            return await output;
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("[Clipboard] wl-paste did not answer within {Timeout} ms.", CommandTimeout.TotalMilliseconds);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Clipboard] Failed to get the text value from the clipboard with wl-paste.");
            return null;
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Throws when wl-copy fails, like xsel does: the clipboard would keep its previous text, and a price check would
    /// show that item. The callers log the exception.
    /// </remarks>
    public async Task SetText(string? text)
    {
        // wl-copy keeps a background process that serves the text until the clipboard changes. Its output is not
        // redirected, since that process would keep the pipes open and the wait below would never end.
        var startInfo = CreateStartInfo("wl-copy", ["--type", "text/plain;charset=utf-8"]);
        startInfo.RedirectStandardInput = true;

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("wl-copy did not start.");

        try
        {
            await process.StandardInput.WriteAsync(text ?? string.Empty);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // wl-copy exited before it read the text, like when it can't create its temporary folder. Its exit code
            // below says so.
        }

        using var timeout = new CancellationTokenSource(CommandTimeout);
        try
        {
            await WaitForExit(process, timeout.Token);
        }
        catch (OperationCanceledException ex)
        {
            throw new InvalidOperationException($"wl-copy did not answer within {CommandTimeout.TotalMilliseconds} ms.", ex);
        }

        // A failure before the text reaches the clipboard, like a missing temporary folder, exits with 1 and leaves the
        // previous text in place.
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"wl-copy failed with exit code {process.ExitCode}.");
        }
    }

    /// <summary>
    /// Waits for the command to finish, and kills it when it doesn't answer in time, so a hung command doesn't stay
    /// behind after every clipboard read.
    /// </summary>
    private static async Task WaitForExit(Process process, CancellationToken cancellationToken)
    {
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            throw;
        }
    }

    private ProcessStartInfo CreateStartInfo(string command, string[] arguments)
    {
        var startInfo = new ProcessStartInfo(CommandFolder == null ? command : Path.Combine(CommandFolder, command), arguments)
        {
            UseShellExecute = false,
        };

        // Avalonia replaces WAYLAND_DISPLAY with a fake value, see WaylandSession.
        startInfo.Environment["WAYLAND_DISPLAY"] = WaylandSession.Display;

        // wl-copy and wl-paste come from the system, so they must not load the AppImage's older libraries.
        if (!string.IsNullOrEmpty(AppDir))
        {
            XdgOpen.RemoveAppImageVariables(startInfo.Environment, AppDir);
        }

        return startInfo;
    }
}

