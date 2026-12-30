#pragma warning disable CA1416 // The tested methods don't call macOS, so they also run on the Windows CI.
using Sidekick.Common.Platform.MacOS;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class MacOSProcessProviderTests
{
    [Theory]
    [InlineData("com.GGG.PathOfExile", true)]
    [InlineData("com.GGG.PathOfExile2", true)]
    [InlineData("com.electron.exiled-exchange-2", false)]
    [InlineData(null, false)]
    public void IsGame_MatchesTheGamesBundleIds(string? bundleId, bool expected)
    {
        Assert.Equal(expected, MacOSProcessProvider.IsGame(bundleId));
    }

    [Fact]
    public void GetClientLogPath_IsDifferentForEachGame()
    {
        Assert.EndsWith(Path.Combine("com.GGG.PathOfExile", "Logs", "Client.txt"), MacOSProcessProvider.GetClientLogPath("com.GGG.PathOfExile"));
        Assert.EndsWith(Path.Combine("Path of Exile 2", "Cache", "Logs", "Client.txt"), MacOSProcessProvider.GetClientLogPath("com.GGG.PathOfExile2"));
        Assert.Null(MacOSProcessProvider.GetClientLogPath("com.apple.finder"));
    }
}
