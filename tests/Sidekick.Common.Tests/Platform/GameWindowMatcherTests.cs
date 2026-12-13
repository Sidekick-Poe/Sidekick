using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Tests.Platform;

public class GameWindowMatcherTests
{
    [Theory]
    [InlineData("steam_app_2694490", null, null)]
    [InlineData("steam_app_238960", null, null)]
    [InlineData("pathofexile_x64steam.exe", null, null)]
    [InlineData(null, "PathOfExileSteam.exe", null)]
    [InlineData("", "", "Path of Exile 2")]
    public void IsGame_MatchesGameWindows(string? windowClass, string? windowName, string? title)
    {
        Assert.True(GameWindowMatcher.IsGame(windowClass, windowName, title));
    }

    [Theory]
    [InlineData("org.kde.konsole", "konsole", "~ : bash — Konsole")]
    [InlineData("brave-browser", "brave", "Path of Exile 2 - Brave")]
    [InlineData("steam", "steam", "Steam")]
    [InlineData("", "", "")]
    [InlineData(null, null, null)]
    public void IsGame_IgnoresOtherWindows(string? windowClass, string? windowName, string? title)
    {
        Assert.False(GameWindowMatcher.IsGame(windowClass, windowName, title));
    }
}
