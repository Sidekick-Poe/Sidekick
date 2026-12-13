using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Folder;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Opens folders through <see cref="XdgOpen"/>, so the file manager doesn't inherit the AppImage's bundled libraries.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxFolderProvider(ILogger<FolderProvider> logger) : FolderProvider(logger)
{
    /// <inheritdoc />
    protected override void Start(string path)
    {
        if (!XdgOpen.IsAvailable)
        {
            base.Start(path);
            return;
        }

        XdgOpen.Start(path);
    }
}
