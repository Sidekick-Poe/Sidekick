using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sidekick.Common.Platform.Input;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.MacOS;
using Sidekick.Common.Platform.Windows;
using Sidekick.Common.Platform.Windows.Processes;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class PlatformOrchestratorTests
{
    /// <summary>
    /// Each platform's classes only work there: the Windows ones call Win32, the Linux ones need X11, KDE or xdg-open, the
    /// macOS ones call AppKit.
    /// </summary>
    [Theory]
    [InlineData(typeof(IProcessProvider), typeof(WindowsProcessProvider), typeof(LinuxProcessProvider), typeof(MacOSProcessProvider))]
    [InlineData(typeof(IHotkeyBlocker), typeof(WindowsHotkeyBlocker), typeof(LinuxHotkeyBlocker), typeof(MacOSHotkeyBlocker))]
    [InlineData(typeof(IBrowserProvider), typeof(WindowsBrowserProvider), typeof(LinuxBrowserProvider), typeof(MacOSBrowserProvider))]
    [InlineData(typeof(IFolderProvider), typeof(WindowsFolderProvider), typeof(LinuxFolderProvider), typeof(MacOSFolderProvider))]
    [InlineData(typeof(IOverlayProvider), typeof(WindowsOverlayProvider), typeof(LinuxOverlayProvider), typeof(MacOSOverlayProvider))]
    // The Linux one sets its mutex options: the Windows one must not move Windows' mutex out of the user's session.
    [InlineData(typeof(IInterprocessService), typeof(WindowsInterprocessService), typeof(LinuxInterprocessService), typeof(MacOSInterprocessService))]
    public void AddSidekickCommonPlatform_RegistersThisPlatformsService(Type service, Type windows, Type linux, Type macOS)
    {
        var services = new ServiceCollection().AddSidekickCommonPlatform();

        var descriptor = Assert.Single(services, registered => registered.ServiceType == service);
        var expected = OperatingSystem.IsWindows() ? windows : OperatingSystem.IsMacOS() ? macOS : linux;
        Assert.Equal(expected, descriptor.ImplementationType);
    }

    /// <summary>
    /// Sidekick only starts the services in this list. Without them, KDE would never block the hotkeys or read the wheel.
    /// </summary>
    [Fact]
    public void AddSidekickCommonPlatform_StartsTheKdeServicesOnLinux()
    {
        using var provider = new ServiceCollection().AddSidekickCommonPlatform().BuildServiceProvider();

        var started = provider.GetRequiredService<IOptions<SidekickConfiguration>>().Value.InitializableServices;
        Assert.Equal(OperatingSystem.IsLinux(), started.Contains(typeof(KdeHotkeyService)));
        Assert.Equal(OperatingSystem.IsLinux(), started.Contains(typeof(KdeWheelService)));
    }
}
