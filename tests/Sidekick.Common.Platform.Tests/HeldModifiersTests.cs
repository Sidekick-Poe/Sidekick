using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class HeldModifiersTests
{
    [Theory]
    [InlineData(new[] { "Ctrl+C" }, new[] { "Ctrl" }, new[] { "C" })]
    [InlineData(new[] { "Ctrl+Alt+C" }, new[] { "Ctrl" }, new[] { "Alt+C" })]
    [InlineData(new[] { "Ctrl+F", "Ctrl+V" }, new[] { "Ctrl" }, new[] { "F", "V" })]
    [InlineData(new[] { "Ctrl+Num+" }, new[] { "Ctrl" }, new[] { "Num+" })]
    [InlineData(new[] { "Ctrl+C" }, new[] { "Shift" }, new[] { "Ctrl+C" })]
    [InlineData(new[] { "Ctrl+C" }, new[] { "Alt" }, new[] { "Ctrl+C" })]
    [InlineData(new[] { "Ctrl+F", "Ctrl+A", "Ctrl+V", "Enter" }, new[] { "Ctrl" }, new[] { "Ctrl+F", "Ctrl+A", "Ctrl+V", "Enter" })]
    [InlineData(new[] { "Ctrl+Shift+C" }, new[] { "Ctrl", "Shift" }, new[] { "C" })]
    public void Remove_LeavesOutModifiersHeldForEveryStroke(string[] keyStrokes, string[] heldModifiers, string[] expected)
    {
        Assert.Equal(expected, HeldModifiers.Remove(keyStrokes, heldModifiers));
    }
}
