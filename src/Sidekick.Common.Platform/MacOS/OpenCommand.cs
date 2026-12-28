using System.Diagnostics;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Opens URLs and folders with their default app, through macOS' open command.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
internal static class OpenCommand
{
    /// <summary>
    /// Opens a URL or a path.
    /// </summary>
    /// <param name="target">The absolute URL or path.</param>
    public static void Start(string target)
    {
        using var process = Process.Start("/usr/bin/open", [target]);
    }
}
