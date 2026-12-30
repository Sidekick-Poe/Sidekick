using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Opens URLs in the default browser.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSBrowserProvider(ILogger<MacOSBrowserProvider> logger) : IBrowserProvider
{
    /// <inheritdoc />
    public void OpenUri(Uri uri)
    {
        logger.LogInformation("[Browser] Opening: {uri}", uri.AbsoluteUri);

        try
        {
            OpenCommand.Start(uri.AbsoluteUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Browser] Failed to open URL: {uri}", uri.AbsoluteUri);
        }
    }
}
