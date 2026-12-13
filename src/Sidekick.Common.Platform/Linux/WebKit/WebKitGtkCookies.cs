using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Linux.WebKit;

/// <summary>
/// Reads the cookies of a WebKitGTK web view. Avalonia's web view has no cookie manager with WebKitGTK, so logins that
/// wait for a cookie never completed on Linux.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public static class WebKitGtkCookies
{
    private const string LibWebKit = "libwebkit2gtk-4.1.so.0";
    private const string LibSoup = "libsoup-3.0.so.0";
    private const string LibGLib = "libglib-2.0.so.0";

    private delegate int SourceFunc(nint data);

    private delegate void AsyncReadyCallback(nint sourceObject, nint result, nint data);

    // Kept in static fields, so the garbage collector never frees a callback that GLib still holds.
    private static readonly SourceFunc StartCallback = Start;
    private static readonly AsyncReadyCallback FinishCallback = Finish;

    private static readonly Lazy<bool> Available = new(() => NativeLibrary.TryLoad(LibWebKit, out _) && NativeLibrary.TryLoad(LibSoup, out _));

    private sealed record Request(Func<nint> GetWebView, string Uri, TaskCompletionSource<Dictionary<string, string>> Completion);

    /// <summary>
    /// Gets a value indicating whether WebKitGTK 4.1 and libsoup 3 are installed. Older versions are not supported.
    /// </summary>
    public static bool IsAvailable => Available.Value;

    /// <summary>
    /// Gets the cookies that the web view would send to a URI, http-only cookies included, by name.
    /// </summary>
    /// <param name="getWebView">Gets the WebKitWebView, or 0 once it is destroyed. Called on the GLib thread, since the
    /// window can close before the call runs.</param>
    /// <param name="uri">The URI of the cookies.</param>
    public static Task<Dictionary<string, string>> GetAsync(Func<nint> getWebView, string uri)
    {
        var request = new Request(getWebView, uri, new TaskCompletionSource<Dictionary<string, string>>(TaskCreationOptions.RunContinuationsAsynchronously));

        // WebKitGTK must be called on the thread that runs GLib's default main context.
        var handle = GCHandle.Alloc(request);
        g_main_context_invoke(0, Marshal.GetFunctionPointerForDelegate(StartCallback), GCHandle.ToIntPtr(handle));
        return request.Completion.Task;
    }

    private static int Start(nint data)
    {
        var handle = GCHandle.FromIntPtr(data);
        var request = (Request)handle.Target!;
        try
        {
            var webView = request.GetWebView();
            if (webView == 0)
            {
                handle.Free();
                request.Completion.TrySetResult([]);
                return 0;
            }

            var context = webkit_web_view_get_context(webView);
            var cookieManager = webkit_web_context_get_cookie_manager(context);
            webkit_cookie_manager_get_cookies(cookieManager, request.Uri, 0, Marshal.GetFunctionPointerForDelegate(FinishCallback), data);
        }
        catch (Exception e)
        {
            handle.Free();
            request.Completion.TrySetException(e);
        }

        // Runs once.
        return 0;
    }

    private static void Finish(nint sourceObject, nint result, nint data)
    {
        var handle = GCHandle.FromIntPtr(data);
        var request = (Request)handle.Target!;
        handle.Free();

        var list = webkit_cookie_manager_get_cookies_finish(sourceObject, result, out var error);
        if (error != 0)
        {
            // GError holds a domain and a code, then the message.
            var message = Marshal.PtrToStringUTF8(Marshal.ReadIntPtr(error, 8));
            g_error_free(error);
            request.Completion.TrySetException(new InvalidOperationException(message));
            return;
        }

        var cookies = new Dictionary<string, string>();
        try
        {
            // Each GList node holds its data, then the next node.
            for (var node = list; node != 0; node = Marshal.ReadIntPtr(node, IntPtr.Size))
            {
                var cookie = Marshal.ReadIntPtr(node);
                var name = Marshal.PtrToStringUTF8(soup_cookie_get_name(cookie));
                if (name != null)
                {
                    cookies[name] = Marshal.PtrToStringUTF8(soup_cookie_get_value(cookie)) ?? string.Empty;
                }
            }

            request.Completion.TrySetResult(cookies);
        }
        catch (Exception e)
        {
            request.Completion.TrySetException(e);
        }
        finally
        {
            for (var node = list; node != 0; node = Marshal.ReadIntPtr(node, IntPtr.Size))
            {
                soup_cookie_free(Marshal.ReadIntPtr(node));
            }

            g_list_free(list);
        }
    }

    [DllImport(LibGLib)]
    private static extern void g_main_context_invoke(nint context, nint function, nint data);

    [DllImport(LibGLib)]
    private static extern void g_list_free(nint list);

    [DllImport(LibGLib)]
    private static extern void g_error_free(nint error);

    [DllImport(LibWebKit)]
    private static extern nint webkit_web_view_get_context(nint webView);

    [DllImport(LibWebKit)]
    private static extern nint webkit_web_context_get_cookie_manager(nint context);

    [DllImport(LibWebKit)]
    private static extern void webkit_cookie_manager_get_cookies(nint cookieManager, [MarshalAs(UnmanagedType.LPUTF8Str)] string uri, nint cancellable, nint callback, nint data);

    [DllImport(LibWebKit)]
    private static extern nint webkit_cookie_manager_get_cookies_finish(nint cookieManager, nint result, out nint error);

    [DllImport(LibSoup)]
    private static extern nint soup_cookie_get_name(nint cookie);

    [DllImport(LibSoup)]
    private static extern nint soup_cookie_get_value(nint cookie);

    [DllImport(LibSoup)]
    private static extern void soup_cookie_free(nint cookie);
}
