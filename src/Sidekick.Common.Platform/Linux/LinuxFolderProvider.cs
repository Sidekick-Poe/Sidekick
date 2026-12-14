using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Opens folders through <see cref="XdgOpen"/>, so the file manager doesn't inherit the AppImage's bundled libraries.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxFolderProvider(ILogger<LinuxFolderProvider> logger) : IFolderProvider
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
            XdgOpen.Start(path);
        }
        catch (Exception e)
        {
            logger.LogError(e, "[Folder] Failed to open the folder {Path}.", path);
        }
    }
}
