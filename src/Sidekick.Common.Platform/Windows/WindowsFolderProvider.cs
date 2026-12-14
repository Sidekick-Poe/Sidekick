using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Windows;

/// <summary>
/// Opens folders with Windows' shell, which starts File Explorer.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public class WindowsFolderProvider(ILogger<WindowsFolderProvider> logger) : IFolderProvider
{
    /// <inheritdoc />
    public void OpenDataFolderPath()
    {
        OpenFolder(SidekickPaths.GetDataFilePath());
    }

    /// <inheritdoc />
    public void OpenFolder(string path)
    {
        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true,
                Verb = "open"
            };
            process.Start();
        }
        catch (Exception e)
        {
            logger.LogError(e, "[Folder] Failed to open the folder {Path}.", path);
        }
    }
}
