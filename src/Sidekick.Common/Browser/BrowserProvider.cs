using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Browser;

public class BrowserProvider(ILogger<BrowserProvider> logger) : IBrowserProvider
{
    public Uri SidekickWebsite => new("https://sidekick-poe.github.io/");

    public Uri GitHubRepository => new("https://github.com/Sidekick-Poe/Sidekick");

    public Uri DiscordServer => new("https://discord.gg/R9HyCpV");

    public void OpenUri(Uri uri)
    {
        logger.LogInformation("[Browser] Opening: {uri}", uri.AbsoluteUri);

        try
        {
            Start(uri.AbsoluteUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Browser] Failed to open URL: {uri}", uri.AbsoluteUri);
        }
    }

    /// <summary>
    /// Opens the URL in the default browser. Linux overrides this, so the browser doesn't inherit the AppImage's bundled libraries.
    /// </summary>
    protected virtual void Start(string url)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true,
        });
    }
}
