using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Sidekick.Common.Browser;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Opens URLs through <see cref="XdgOpen"/>, so the browser doesn't inherit the AppImage's bundled libraries.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxBrowserProvider(ILogger<BrowserProvider> logger) : BrowserProvider(logger)
{
    /// <inheritdoc />
    protected override void Start(string url)
    {
        if (!XdgOpen.IsAvailable)
        {
            base.Start(url);
            return;
        }

        XdgOpen.Start(url);
    }
}
