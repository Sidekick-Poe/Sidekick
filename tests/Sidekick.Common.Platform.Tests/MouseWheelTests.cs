using System.Buffers.Binary;
using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class MouseWheelTests
{
    [Theory]
    [InlineData("1943\n", true)]
    [InlineData("1 1943\n", true)]
    [InlineData("1040\n", false)]
    [InlineData("1943 0\n", false)]
    [InlineData("0\n", false)]
    [InlineData("", false)]
    public void OnlyDevicesWithAWheelAreSupported(string capabilities, bool expected)
    {
        Assert.Equal(expected, MouseWheel.IsSupported(capabilities));
    }

    [Fact]
    public void OneClickOfAHighResolutionWheelCountsOnce()
    {
        byte[] events = [.. Event(2, 11, 15), .. Event(0, 0, 0), .. Event(2, 11, 15), .. Event(2, 8, 1), .. Event(0, 0, 0)];

        Assert.Equal(1, MouseWheel.GetClicks(events));
    }

    [Fact]
    public void ClicksDownAreNegative()
    {
        Assert.Equal(-2, MouseWheel.GetClicks([.. Event(2, 8, -1), .. Event(2, 8, -1)]));
    }

    [Fact]
    public void MovesAndButtonsAreNotClicks()
    {
        Assert.Equal(0, MouseWheel.GetClicks([.. Event(2, 0, 5), .. Event(1, 8, 1), .. Event(2, 6, 1)]));
    }

    private static byte[] Event(ushort type, ushort code, int value)
    {
        var bytes = new byte[MouseWheel.EventSize];
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(16), type);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(18), code);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(20), value);
        return bytes;
    }
}
