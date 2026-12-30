using System.Runtime.Versioning;
using Sidekick.Common.Debugging;
using Sidekick.Common.Platform.MacOS.AppKit;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Finds out whether the game or Sidekick has focus. The game is recognized by its bundle identifier, since both games
/// use the same window title.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSProcessProvider(DebugService debugService) : IProcessProvider
{
    private const string PathOfExile1BundleId = "com.GGG.PathOfExile";

    private const string PathOfExile2BundleId = "com.GGG.PathOfExile2";

    private volatile int gameProcessId;

    /// <summary>
    /// Gets the process id of the game that last had focus, or 0 when it never had.
    /// </summary>
    public int GameProcessId => gameProcessId;

    /// <inheritdoc/>
    public string? ClientLogPath
    {
        get
        {
            var path = GetClientLogPath(Workspace.GetFrontmostApplication()?.BundleId);
            return File.Exists(path) ? path : null;
        }
    }

    /// <inheritdoc/>
    public bool IsPathOfExileInFocus
    {
        get
        {
            var application = Workspace.GetFrontmostApplication();
            if (application != null && IsGame(application.BundleId))
            {
                gameProcessId = application.ProcessId;
                return true;
            }

            return debugService.HotkeysInAnyWindow;
        }
    }

    /// <inheritdoc/>
    public bool IsSidekickInFocus => Workspace.GetFrontmostApplication()?.ProcessId == Environment.ProcessId;

    /// <inheritdoc/>
    public Task Initialize() => Task.CompletedTask;

    internal static bool IsGame(string? bundleId) => bundleId is PathOfExile1BundleId or PathOfExile2BundleId;

    internal static string? GetClientLogPath(string? bundleId)
    {
        var library = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library");
        return bundleId switch
        {
            PathOfExile1BundleId => Path.Combine(library, "Caches", PathOfExile1BundleId, "Logs", "Client.txt"),
            PathOfExile2BundleId => Path.Combine(library, "Application Support", "Path of Exile 2", "Cache", "Logs", "Client.txt"),
            _ => null,
        };
    }
}
