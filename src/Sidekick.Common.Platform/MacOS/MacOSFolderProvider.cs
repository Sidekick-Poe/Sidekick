using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Opens folders in Finder.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSFolderProvider(ILogger<MacOSFolderProvider> logger) : IFolderProvider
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
            OpenCommand.Start(path);
        }
        catch (Exception e)
        {
            logger.LogError(e, "[Folder] Failed to open the folder {Path}.", path);
        }
    }
}
