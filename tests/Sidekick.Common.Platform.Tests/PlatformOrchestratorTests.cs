using Microsoft.Extensions.DependencyInjection;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Windows;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class PlatformOrchestratorTests
{
    /// <summary>
    /// Each platform must get its own "already running" check: the Linux one's mutex options would move Windows' mutex
    /// out of the user's session into the machine-wide namespace.
    /// </summary>
    [Fact]
    public void AddSidekickCommonPlatform_RegistersThisPlatformsInterprocessService()
    {
        var services = new ServiceCollection().AddSidekickCommonPlatform();

        var descriptor = Assert.Single(services, service => service.ServiceType == typeof(IInterprocessService));
        var expected = OperatingSystem.IsWindows() ? typeof(WindowsInterprocessService) : typeof(LinuxInterprocessService);
        Assert.Equal(expected, descriptor.ImplementationType);
    }
}
