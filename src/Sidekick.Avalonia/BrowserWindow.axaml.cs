using System.Net;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using Sidekick.Avalonia.Controls;
using Sidekick.Common.Dialogs;
using Sidekick.Common.Platform;
using Sidekick.Common.Platform.Linux.WebKit;

namespace Sidekick.Avalonia;

public partial class BrowserWindow : BaseWindow
{
    private const int WIDTH = 968;
    private const int HEIGHT = 768;

    private readonly ILogger logger;
    private readonly BrowserDialogProvider.OpenedArgs args;

    private string? userAgent;
    private bool resultSet;

    public BrowserWindow(ILogger logger, BrowserDialogProvider.OpenedArgs args) :
        base(HEIGHT, WIDTH, "BrowserWindow")
    {
        this.logger = logger;
        this.args = args;

        InitializeComponent();

        WebView.NavigationCompleted += WebView_NavigationCompleted;
    }

    /// <summary>
    /// A new window is created for each login, so it is released as soon as it is hidden.
    /// </summary>
    protected override TimeSpan? ReleaseDelay => TimeSpan.Zero;

    protected override void OnOpened(EventArgs e)
    {
        _ = Dispatcher.InvokeAsync(async () =>
        {
            try
            {
                WebView.Navigate(args.Uri);

                WebView.IsVisible = true;

                Activate();
                Focus();

                userAgent = await GetUserAgent();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[BrowserWindow] Error opening the browser window.");

                SetResult(new BrowserDialogProvider.Result(
                          Uri: WebView.Source,
                          Success: false,
                          UserAgent: userAgent,
                          Cookies: new Dictionary<string, string>(),
                          JsonContent: null));

                Close();
            }

            await NormalizeView();
        }, DispatcherPriority.ApplicationIdle);

        base.OnOpened(e);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        logger.LogInformation("[BrowserWindow] Closing the window.");

        SetResult(new BrowserDialogProvider.Result(
                  Uri: WebView.Source,
                  Success: false,
                  UserAgent: userAgent,
                  Cookies: new Dictionary<string, string>(),
                  JsonContent: null));

        base.OnClosing(e);
    }

    private async void WebView_NavigationCompleted(object? sender, WebViewNavigationCompletedEventArgs e)
    {
        try
        {
            logger.LogInformation("[BrowserWindow] Navigation completed at {uri}", WebUtility.UrlDecode(WebView.Source.ToString()));

            var cookies = await GetCookies();
            var jsonContent = await GetPageJson();

            var options = new BrowserDialogProvider.ShouldCompleteArgs(
                Uri: WebView.Source,
                Cookies: cookies,
                JsonContent: jsonContent.Content,
                IsJson: jsonContent.IsJson);

            if (!args.ShouldComplete.Invoke(options))
            {
                return;
            }

            logger.LogInformation("[BrowserWindow] Completing the browser request.");

            SetResult(new BrowserDialogProvider.Result(
                Uri: WebView.Source,
                Success: true,
                UserAgent: userAgent,
                Cookies: cookies,
                JsonContent: jsonContent.Content));

            Close();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrowserWindow] Error handling navigation completion.");
        }
    }

    private async Task<string?> GetUserAgent()
    {
        try
        {
            var result = await WebView.InvokeScript("navigator.userAgent");
            return result?.Trim('"');
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrowserWindow] Error getting user agent.");
            return null;
        }
    }

    private async Task<Dictionary<string, string>> GetCookies()
    {
        var cookieDictionary = new Dictionary<string, string>();
        var cookieManager = WebView.TryGetCookieManager();
        if (cookieManager == null && PlatformOrchestrator.IsLinux)
        {
            return await GetWebKitGtkCookies() ?? cookieDictionary;
        }

        if (cookieManager != null)
        {
            var cookies = await cookieManager.GetCookiesAsync();

            foreach (var cookie in cookies)
            {
                cookieDictionary[cookie.Name] = cookie.Value;
            }
        }

        return cookieDictionary;
    }

    /// <summary>
    /// Avalonia's web view has no cookie manager with WebKitGTK, so the cookies are read from WebKitGTK itself.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    private async Task<Dictionary<string, string>?> GetWebKitGtkCookies()
    {
        if (!WebKitGtkCookies.IsAvailable || WebView.TryGetPlatformHandle() is not IGtkWebViewPlatformHandle handle || WebView.Source == null)
        {
            return null;
        }

        try
        {
            return await WebKitGtkCookies.GetAsync(() => handle.WebKitWebView, WebView.Source.ToString()).WaitAsync(TimeSpan.FromSeconds(5));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrowserWindow] Error getting the cookies from WebKitGTK.");
            return null;
        }
    }

    private async Task<(bool IsJson, string Content)> GetPageJson()
    {
        try
        {
            var result = await WebView.InvokeScript(@"
                (function() {
                    try {
                        let content = document.body.innerHTML;

                        if (document.body.childNodes.length > 0) {
                            if (document.body.childNodes[0].innerHTML) {
                                content = document.body.childNodes[0].innerHTML;
                            } else if (document.body.childNodes[0].data) {
                                content = document.body.childNodes[0].data;
                            }
                        }

                        JSON.parse(content);

                        return content;
                    } catch {
                        return null;
                    }
                })();
            ");

            if (string.IsNullOrEmpty(result) || result == "null")
            {
                logger.LogInformation("[BrowserWindow] The content is not JSON.");
                return (false, string.Empty);
            }

            logger.LogInformation("[BrowserWindow] The content is JSON.");
            return (true, result.Trim('"'));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrowserWindow] Error determining if content is JSON.");
            return (false, string.Empty);
        }
    }

    private void SetResult(BrowserDialogProvider.Result result)
    {
        if (resultSet)
        {
            return;
        }

        resultSet = true;
        args.TaskCompletion.TrySetResult(result);
    }
}