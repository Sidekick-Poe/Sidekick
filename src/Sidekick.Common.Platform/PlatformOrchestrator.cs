using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Runtime.Versioning;
using SharpHook.Providers;
using Sidekick.Common.Platform.Clipboard;
using Sidekick.Common.Platform.GameLogs;
using Sidekick.Common.Platform.Input;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Linux.Dependencies;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.WebKit;
using Sidekick.Common.Platform.MacOS;
using WaylandClipboard = Sidekick.Common.Platform.Linux.Wayland.WaylandClipboard;

namespace Sidekick.Common.Platform;

/// <summary>
/// Centralizes platform detection, initialization, and service registration.
/// Determines the operating system and session type (X11/Wayland/KDE),
/// and selects the appropriate platform-specific implementations.
/// </summary>
public static class PlatformOrchestrator
{
    /// <summary>
    /// Gets a value indicating whether the current platform is Windows.
    /// </summary>
    public static bool IsWindows => OperatingSystem.IsWindows();

    /// <summary>
    /// Gets a value indicating whether the current platform is Linux.
    /// </summary>
    [SupportedOSPlatformGuard(PlatformNames.Linux)]
    public static bool IsLinux => OperatingSystem.IsLinux();

    /// <summary>
    /// Gets a value indicating whether the current platform is macOS.
    /// </summary>
    [SupportedOSPlatformGuard(PlatformNames.MacOS)]
    public static bool IsMacOS => OperatingSystem.IsMacOS();

    /// <summary>
    /// Gets a value indicating whether the Wayland clipboard (wl-clipboard) should be used.
    /// True only on KDE Wayland when wl-clipboard is installed.
    /// </summary>
    private static bool UseWaylandClipboard => IsLinux && WaylandClipboard.IsUsed;

    /// <summary>
    /// Performs platform-specific initialization before the application starts.
    /// On Linux, this sets environment variables for native libraries, initializes the Wayland session, selects the
    /// backend SharpHook uses for the keyboard and mouse hooks and makes sure .NET sees when a program it started ended.
    /// Call this once at the very beginning of <c>Program.Main</c>, before building the app.
    /// </summary>
    public static void Initialize()
    {
        if (!IsLinux) return;

        // Force WebKitGTK and Mesa to avoid GPU-backed rendering paths that can fail on some Linux drivers.
        Linux.X11.Libc.setenv("WEBKIT_DISABLE_DMABUF_RENDERER", "1", 1);
        Linux.X11.Libc.setenv("WEBKIT_DISABLE_COMPOSITING_MODE", "1", 1);
        Linux.X11.Libc.setenv("LIBGL_ALWAYS_SOFTWARE", "1", 1);

        WaylandSession.Initialize();

        // Must run before anything loads the SharpHook backend, which locks the mode.
        UioHookProvider.Instance.SetLinuxMode(LinuxHookMode.Initialize());

        // Must run before anything starts another program.
        GLibChildWatch.Start();
    }

    /// <summary>
    /// Registers all platform-specific services in the DI container.
    /// Delegates to the orchestrator to select the correct implementations
    /// based on the detected platform and session type.
    /// </summary>
    /// <param name="services">The service collection to register services in.</param>
    /// <returns>The service collection with platform services registered.</returns>
    public static IServiceCollection AddSidekickCommonPlatform(this IServiceCollection services)
    {
        services.TryAddTransient<IClipboardProvider, ClipboardProvider>();
        RegisterClipboardService(services);

        RegisterInterprocessService(services);
        RegisterProcessProvider(services);
        RegisterHotkeyBlocker(services);

        services.AddSidekickInitializableService<IInputProvider, InputProvider>();
        services.TryAddSingleton<IGameLogProvider, GameLogProvider>();

        RegisterBrowserProvider(services);
        RegisterFolderProvider(services);
        RegisterOverlayProvider(services);

        RegisterLinuxDependencies(services);

        return services;
    }

    private static void RegisterClipboardService(IServiceCollection services)
    {
        if (UseWaylandClipboard)
        {
            services.TryAddTransient<ISystemClipboard, WaylandClipboard>();
        }
        else
        {
            services.TryAddTransient<ISystemClipboard, TextCopyClipboard>();
        }
    }

    private static void RegisterInterprocessService(IServiceCollection services)
    {
        if (OperatingSystem.IsWindows())
        {
            services.TryAddSingleton<IInterprocessService, Windows.WindowsInterprocessService>();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<IInterprocessService, LinuxInterprocessService>();
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.TryAddSingleton<IInterprocessService, MacOSInterprocessService>();
        }
    }

    private static void RegisterProcessProvider(IServiceCollection services)
    {
        if (OperatingSystem.IsWindows())
        {
            services.AddSidekickInitializableService<IProcessProvider, Windows.Processes.WindowsProcessProvider>();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<Linux.X11.X11Connection>();
            services.TryAddSingleton<KWinFocusWatcher>();
            services.AddSidekickInitializableService<IProcessProvider, LinuxProcessProvider>();
            services.TryAddSingleton<LinuxProcessProvider>(serviceProvider =>
                (LinuxProcessProvider)serviceProvider.GetRequiredService<IProcessProvider>());
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.AddSidekickInitializableService<IProcessProvider, MacOSProcessProvider>();
            services.TryAddSingleton<MacOSProcessProvider>(serviceProvider =>
                (MacOSProcessProvider)serviceProvider.GetRequiredService<IProcessProvider>());
        }
    }

    private static void RegisterHotkeyBlocker(IServiceCollection services)
    {
        if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<KdeShortcuts>();
            services.TryAddSingleton<IHotkeyBlocker, Linux.LinuxHotkeyBlocker>();
            services.AddSidekickInitializableService<KdeHotkeyService>();
            services.AddSidekickInitializableService<KdeWheelService>();
        }
        else if (OperatingSystem.IsWindows())
        {
            services.TryAddSingleton<IHotkeyBlocker, Windows.WindowsHotkeyBlocker>();
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.TryAddSingleton<IHotkeyBlocker, MacOSHotkeyBlocker>();
        }
    }

    private static void RegisterBrowserProvider(IServiceCollection services)
    {
        if (OperatingSystem.IsWindows())
        {
            services.TryAddSingleton<IBrowserProvider, Windows.WindowsBrowserProvider>();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<IBrowserProvider, LinuxBrowserProvider>();
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.TryAddSingleton<IBrowserProvider, MacOSBrowserProvider>();
        }
    }

    private static void RegisterFolderProvider(IServiceCollection services)
    {
        if (OperatingSystem.IsWindows())
        {
            services.TryAddSingleton<IFolderProvider, Windows.WindowsFolderProvider>();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<IFolderProvider, LinuxFolderProvider>();
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.TryAddSingleton<IFolderProvider, MacOSFolderProvider>();
        }
    }

    private static void RegisterOverlayProvider(IServiceCollection services)
    {
        if (OperatingSystem.IsWindows())
        {
            services.TryAddSingleton<IOverlayProvider, Windows.WindowsOverlayProvider>();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.TryAddSingleton<IOverlayProvider, LinuxOverlayProvider>();
            services.TryAddSingleton<LinuxOverlayProvider>(serviceProvider =>
                (LinuxOverlayProvider)serviceProvider.GetRequiredService<IOverlayProvider>());
        }
        else if (OperatingSystem.IsMacOS())
        {
            services.TryAddSingleton<IOverlayProvider, MacOSOverlayProvider>();
        }
    }

    private static void RegisterLinuxDependencies(IServiceCollection services)
    {
        if (!OperatingSystem.IsLinux()) return;

        services.AddSingleton<IDependency, XselDependency>();
        services.AddSingleton<IDependency, WebKitGtkDependency>();
        services.AddSingleton<LinuxDependencyChecker>();
    }
}
