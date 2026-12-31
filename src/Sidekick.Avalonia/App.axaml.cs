using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;
using Sidekick.Avalonia.Controls;
using Sidekick.Avalonia.Localization;
using Sidekick.Avalonia.Services;
using Sidekick.Common;
using Sidekick.Common.Dialogs;
using Sidekick.Common.Platform;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Linux.Dependencies;
using Sidekick.Common.Settings.Localization;
using Sidekick.Common.Ui.Localization;
using Sidekick.Common.Ui.Views;
using Sidekick.Web;

namespace Sidekick.Avalonia;

public partial class App : Application
{
    public static ServerAppHost? ServerAppHost { get; private set; }
    public static ServerAppHost RequiredServerAppHost => ServerAppHost ?? throw new Exception("ServerAppHost not initialized.");

    private int isHandlingFatalException;
    private volatile bool isShuttingDown;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        try
        {
            if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            {
                throw new Exception("Unsupported application type.");
            }

            AppDomain.CurrentDomain.UnhandledException += (_, e)
                => HandleException(e.ExceptionObject as Exception ?? new Exception("Unknown exception"));

            ServerAppHost = new ServerAppHost(SidekickApplicationType.Avalonia);
            var tcs = new TaskCompletionSource();
            _ = Task.Run(async () =>
            {
                try
                {
                    ServerAppHost.Start(services =>
                    {
                        services.TryAddSingleton<IViewLocator, AvaloniaViewLocator>();
                        services.TryAddSingleton<IApplicationService, AvaloniaApplicationService>();
                        services.TryAddSingleton<AvaloniaCultureHandler>();
                        services.TryAddSingleton<AvaloniaDialogsHandler>();
                        services.TryAddSingleton<AvaloniaBrowserDialogHandler>();
                        services.TryAddSingleton<AvaloniaTransparentDialogProvider>();
                    });
                    tcs.TrySetResult();

                    // Resolved now, since the services are disposed once the server stops.
                    var logger = ServerAppHost.Application.Services.GetRequiredService<ILogger<App>>();
                    await ServerAppHost.RunTask;

                    // The host also stops by itself when the system or a terminal asks the process to quit (SIGTERM at Linux shutdown, Ctrl+C),
                    // and cancels the default termination, so the windows would keep an empty process alive.
                    if (!isShuttingDown)
                    {
                        logger.LogInformation("[App] The server stopped on its own, exiting.");
                        Environment.Exit(0);
                    }
                }
                catch (Exception ex)
                {
                    HandleException(ex);
                }
            });

            tcs.Task.GetAwaiter().GetResult();

            // Checked once the services are started, so that the message can be translated.
            var checker = ServerAppHost.Application.Services.GetService<LinuxDependencyChecker>();
            var missingDependencies = checker?.GetMissingDependencies().ToList() ?? new List<IDependency>();
            if (missingDependencies.Count > 0)
            {
                ShowLinuxDependencies(missingDependencies);
                base.OnFrameworkInitializationCompleted();
                return;
            }

            _ = CheckIsAlreadyRunning();

            // Triggers the constructor of specific handler
            _ = RequiredServerAppHost.Application.Services.GetRequiredService<AvaloniaCultureHandler>();
            _ = RequiredServerAppHost.Application.Services.GetRequiredService<AvaloniaDialogsHandler>();
            _ = RequiredServerAppHost.Application.Services.GetRequiredService<AvaloniaBrowserDialogHandler>();
            _ = RequiredServerAppHost.Application.Services.GetRequiredService<AvaloniaTransparentDialogProvider>();

            var viewLocator = RequiredServerAppHost.Application.Services.GetRequiredService<IViewLocator>();
            viewLocator.Open(SidekickViewType.Splash, "/");

            desktop.ShutdownRequested += (_, _) =>
            {
                isShuttingDown = true;
                Task.Run(RequiredServerAppHost.Dispose).Wait();
                Environment.Exit(0);
            };

            InitializeTray();

            if (ServerAppHost == null)
            {
                throw new Exception("Could not initialize server app host.");
            }

            base.OnFrameworkInitializationCompleted();
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
    }

    private static void ShowLinuxDependencies(IReadOnlyList<IDependency> missingDependencies)
    {
        var services = RequiredServerAppHost.Application.Services;

        // The culture is otherwise set asynchronously, after the window would already be built.
        var uiLanguageProvider = services.GetRequiredService<IUiLanguageProvider>();
        CultureInfo.CurrentUICulture = Task.Run(uiLanguageProvider.Get).GetAwaiter().GetResult();

        var window = new LinuxDependenciesWindow(missingDependencies, services.GetRequiredService<IStringLocalizer<UiResources>>(), services.GetRequiredService<IStringLocalizer<AvaloniaResources>>());
        window.Closed += (_, _) => Environment.Exit(0);
        window.Show();
    }

    private async Task CheckIsAlreadyRunning()
    {
        try
        {
            // Wait a second before starting to listen to interprocess communications.
            await Task.Delay(2000);
            var interprocessService = ServerAppHost?.Application.Services.GetService<IInterprocessService>();
            if (interprocessService?.IsAlreadyRunning() == true)
            {
                var window = new DialogWindow(DialogProvider.Type.Ok,
                                              "Another instance of Sidekick is already running. Make sure to close all instances of Sidekick inside the Task Manager.");
                window.Show();
                await window.Task;
                Environment.Exit(0);
            }
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
    }

    private void InitializeTray()
    {
        var resources = RequiredServerAppHost.Application.Services.GetRequiredService<IStringLocalizer<UiResources>>();
        var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "favicon.ico");

        var openHomeCommand = new SimpleCommand(() =>
        {
            var viewLocator = RequiredServerAppHost.Application.Services.GetRequiredService<IViewLocator>();
            viewLocator.Open(SidekickViewType.Standard, "/item");
        });

        var homeItem = new NativeMenuItem
        {
            Command = openHomeCommand,
        };

        var openWebsiteItem = new NativeMenuItem
        {
            Command = new SimpleCommand(() =>
            {
                var browserProvider = RequiredServerAppHost.Application.Services.GetRequiredService<IBrowserProvider>();
                browserProvider.OpenUri(SidekickUrls.SidekickWebsite);
            }),
        };

        var exitItem = new NativeMenuItem
        {
            Command = new SimpleCommand(() =>
            {
                var applicationService = RequiredServerAppHost.Application.Services.GetRequiredService<IApplicationService>();
                applicationService.Shutdown();
            }),
        };

        void UpdateLabels()
        {
            homeItem.Header = resources.Home;
            openWebsiteItem.Header = resources.Open_Website;
            exitItem.Header = resources.Exit;
        }

        UpdateLabels();

        var titleItem = new NativeMenuItem("Sidekick - " + RequiredServerAppHost.Application.Services.GetRequiredService<IApplicationService>().GetVersion())
        {
            // Enabled so Linux trays don't grey out its icon.
            Command = openHomeCommand,
        };

        var trayIcon = new TrayIcon
        {
            Command = openHomeCommand,
            Menu = new NativeMenu
            {
                titleItem,
                new NativeMenuItemSeparator(),
                homeItem,
                openWebsiteItem,
                new NativeMenuItemSeparator(),
                exitItem,
            }
        };

        // The menu labels are plain strings, so refresh them when the user changes the language.
        var uiLanguageProvider = RequiredServerAppHost.Application.Services.GetRequiredService<IUiLanguageProvider>();
        uiLanguageProvider.OnLanguageChanged += cultureInfo =>
        {
            _ = Dispatcher.InvokeAsync(() =>
            {
                // Set the culture here too, since the culture handler may not have updated the UI thread yet.
                CultureInfo.CurrentUICulture = cultureInfo;
                UpdateLabels();
            });
        };

        if (File.Exists(iconPath))
        {
            trayIcon.Icon = new WindowIcon(iconPath);
            titleItem.Icon = new Bitmap(iconPath);
        }

        var tray = new TrayIcons
        {
            trayIcon,
        };

        TrayIcon.SetIcons(Current!, tray);
    }

    private void HandleException(Exception ex)
    {
        if (Interlocked.Exchange(ref isHandlingFatalException, 1) == 1)
        {
            return;
        }

        _ = Dispatcher.InvokeAsync(async () =>
        {
            if (Debugger.IsAttached)
            {
                Debugger.Break();
            }

            var logger = ServerAppHost?.Application.Services.GetService<ILogger<App>>();
            logger?.LogCritical(ex, "[App] Application critical error");

            var keyboardProvider = ServerAppHost?.Application.Services.GetService<IInputProvider>();
            keyboardProvider?.UnregisterHooks();

            var viewLocator = ServerAppHost?.Application.Services.GetService<IViewLocator>();
            viewLocator?.Close(SidekickViewType.Overlay);
            viewLocator?.Close(SidekickViewType.Splash);
            viewLocator?.Close(SidekickViewType.Standard);

            var window = new DialogWindow(DialogProvider.Type.Ok, $"Unexpected error: {ex.Message}");
            window.Show();

            await window.Task;

            Environment.Exit(0);
        });
    }
}
