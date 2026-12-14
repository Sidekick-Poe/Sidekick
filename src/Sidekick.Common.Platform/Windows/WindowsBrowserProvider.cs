using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Windows;

/// <summary>
/// Opens URLs with Windows' shell, which starts the default browser.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public class WindowsBrowserProvider(ILogger<WindowsBrowserProvider> logger) : IBrowserProvider
{
    /// <inheritdoc />
    public Uri SidekickWebsite => new("https://sidekick-poe.github.io/");

    /// <inheritdoc />
    public Uri GitHubRepository => new("https://github.com/Sidekick-Poe/Sidekick");

    /// <inheritdoc />
    public Uri DiscordServer => new("https://discord.gg/R9HyCpV");

    /// <inheritdoc />
    public void OpenUri(Uri uri)
    {
        logger.LogInformation("[Browser] Opening: {uri}", uri.AbsoluteUri);

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = uri.AbsoluteUri,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Browser] Failed to open URL: {uri}", uri.AbsoluteUri);
        }
    }
}
