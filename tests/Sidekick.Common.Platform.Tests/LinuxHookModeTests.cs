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
}
