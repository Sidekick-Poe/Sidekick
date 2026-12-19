using SharpHook.Data;
using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class LinuxHookModeTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("xrecord")]
    [InlineData("something")]
    public void FromEnvironment_UsesXRecordByDefault(string? value)
    {
        Assert.Equal(LinuxMode.XRecord, LinuxHookMode.FromEnvironment(value));
    }

    [Theory]
    [InlineData("libinput")]
    [InlineData("LibInput")]
    public void FromEnvironment_KeepsLibinputWhenAsked(string value)
    {
        Assert.Equal(LinuxMode.AutoXRecord, LinuxHookMode.FromEnvironment(value));
    }

    [Theory]
    [InlineData(true, LinuxMode.AutoXRecord)]
    [InlineData(false, LinuxMode.XRecord)]
    public void Resolve_FallsBackToXRecordWithoutAccess(bool canUseInputDevices, LinuxMode expected)
    {
        Assert.Equal(expected, LinuxHookMode.Resolve(LinuxMode.AutoXRecord, () => canUseInputDevices));
    }

    [Fact]
    public void Resolve_DoesNotCheckTheAccessForXRecord()
    {
        var isChecked = false;
        var mode = LinuxHookMode.Resolve(LinuxMode.XRecord, () => isChecked = true);

        Assert.Equal(LinuxMode.XRecord, mode);
        Assert.False(isChecked);
    }

    [Theory]
    [InlineData("3f00733fff 0 0 483ffff17aff32d bfd4444600000000 1 130ff38b17d007 ffe77bfad941dfed fdbeffdf77cfffff fffffffffffffffe\n")] // Logitech G915 TKL
    [InlineData("fffffffe")] // A keyboard on a 32-bit system, which prints 32-bit words.
    public void IsKeyboard_FindsKeyboards(string capabilities)
    {
        Assert.True(LinuxHookMode.IsKeyboard(capabilities));
    }

    [Theory]
    [InlineData("8000 10000000000000 0")] // Power button
    [InlineData("3e000b00000000 0 0 0")] // Video bus (brightness keys)
    [InlineData("40 0 0 0 0 0 0 2800000000 e000000000000 0")] // Headset volume keys
    [InlineData("7cdb000000000000 0 0 0 0")] // Gamepad buttons
    [InlineData("0")]
    [InlineData("")]
    public void IsKeyboard_IgnoresOtherDevices(string capabilities)
    {
        Assert.False(LinuxHookMode.IsKeyboard(capabilities));
    }
}
