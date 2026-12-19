using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Tmds.DBus.Protocol;

namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// Follows the focused window on KDE through a small KWin script. Through XWayland, Sidekick only sees X11 windows, so
/// it can't tell a game in Proton's Wayland mode from any other native Wayland window. The script calls Sidekick on the
/// session bus each time the focus changes or a Sidekick window opens or closes, and first removes the shortcuts of
/// <see cref="KdeShortcuts"/>. It also reports when the cursor enters or leaves the inventory area of the focused window.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public sealed class KWinFocusWatcher(ILogger<KWinFocusWatcher> logger) : IPathMethodHandler, IDisposable
{
    /// <summary>
    /// A fixed name, so a script left over by a Sidekick that didn't exit cleanly is replaced instead of piling up.
    /// </summary>
    private const string ScriptName = "sidekick-focus";

    private const string KWinService = "org.kde.KWin";

    private const string ObjectPath = "/io/github/sidekickpoe/Focus";

    private const string InterfaceName = "io.github.sidekickpoe.Focus";

    private const string MethodName = "ActiveWindowChanged";

    private const string CursorMethodName = "CursorOverInventoryChanged";

    private const string ScriptTemplate = """
        function report(window) {
            // Also runs when Sidekick crashed, so its hotkeys never stay blocked in other windows.
            for (var i = 0; i < {shortcuts}; i++) {
                callDBus("org.kde.kglobalaccel", "/kglobalaccel", "org.kde.KGlobalAccel", "unregister", "{component}", "{action}" + i);
            }
            callDBus("{service}", "{path}", "{interface}", "{method}",
                window ? String(window.resourceClass) : "",
                window ? String(window.caption) : "",
                window ? String(window.pid) : "0");
            reportCursor();
        }
        // The inventory is at the right edge of the picture, 370 wide when the game is 600 high. In a window wider than
        // 2.4:1, the game puts black bars on both sides of the picture.
        var wasOverInventory = false;
        function reportCursor() {
            var isOverInventory = false;
            if (workspace.activeWindow) {
                var area = workspace.activeWindow.clientGeometry;
                var cursor = workspace.cursorPos;
                var right = area.x + area.width - Math.max(0, area.width - area.height * 2.4) / 2;
                isOverInventory = cursor.x >= right - area.height * 370 / 600 && cursor.x < right
                    && cursor.y >= area.y && cursor.y < area.y + area.height;
            }
            if (isOverInventory !== wasOverInventory) {
                wasOverInventory = isOverInventory;
                callDBus("{service}", "{path}", "{interface}", "{cursorMethod}", isOverInventory);
            }
        }
        // The overlay opens and closes without changing the focus, and its close key is only blocked while it is open.
        function reportOwnWindow(window) {
            if (window.pid == {pid}) {
                report(workspace.activeWindow);
            }
        }
        workspace.windowActivated.connect(report);
        workspace.windowAdded.connect(reportOwnWindow);
        workspace.windowRemoved.connect(reportOwnWindow);
        workspace.cursorPosChanged.connect(reportCursor);
        report(workspace.activeWindow);
        """;

    private DBusConnection? connection;

    /// <summary>
    /// The unique bus name of KWin. Only KWin may report the focused window, since any app on the session bus could
    /// call Sidekick.
    /// </summary>
    private string? kwinName;

    private volatile KWinActiveWindow? activeWindow;

    private volatile bool isCursorOverInventory;

    /// <summary>
    /// Raised when the focused window changes, and when a Sidekick window opens or closes, on the session bus thread.
    /// </summary>
    public event Action? ActiveWindowChanged;

    /// <summary>
    /// Gets the focused window, or null until KWin reports it, and on desktops other than KDE.
    /// </summary>
    public KWinActiveWindow? ActiveWindow => activeWindow;

    /// <summary>
    /// Gets a value indicating whether the KWin script loaded and reports the focused window.
    /// </summary>
    public bool IsFollowing { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the cursor is where the game shows the inventory, if the focused window is the game.
    /// Also true while the inventory is closed. False until KWin reports it, and on desktops other than KDE.
    /// </summary>
    public bool IsCursorOverInventory => isCursorOverInventory;

    string IPathMethodHandler.Path => ObjectPath;

    bool IPathMethodHandler.HandlesChildPaths => false;

    /// <summary>
    /// Loads the KWin script. Does nothing outside a KDE Wayland session. A failure is logged and leaves
    /// <see cref="ActiveWindow"/> null, so Sidekick falls back to the X11 active window.
    /// </summary>
    public async Task StartAsync()
    {
        // The runtime directory is only readable by the user, unlike /tmp, where another user could swap the script.
        var runtimeDirectory = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
        if (!WaylandSession.IsKde || DBusAddress.Session == null || string.IsNullOrEmpty(runtimeDirectory))
        {
            return;
        }

        var scriptPath = Path.Combine(runtimeDirectory, $"{ScriptName}-{Environment.ProcessId}.js");
        try
        {
            var bus = new DBusConnection(DBusAddress.Session);
            connection = bus;
            await bus.ConnectAsync();
            kwinName = await GetNameOwnerAsync(bus, KWinService);
            bus.AddMethodHandler(this);

            await using (var file = new FileStream(scriptPath, FileMode.CreateNew, FileAccess.Write))
            await using (var writer = new StreamWriter(file))
            {
                await writer.WriteAsync(ScriptTemplate
                    .Replace("{service}", bus.UniqueName)
                    .Replace("{pid}", Environment.ProcessId.ToString())
                    .Replace("{shortcuts}", KdeShortcuts.MaxShortcuts.ToString())
                    .Replace("{component}", KdeShortcuts.Component)
                    .Replace("{action}", KdeHotkeyActions.ActionPrefix)
                    .Replace("{path}", ObjectPath)
                    .Replace("{interface}", InterfaceName)
                    .Replace("{method}", MethodName)
                    .Replace("{cursorMethod}", CursorMethodName));
            }

            await UnloadScriptAsync(bus);
            var scriptId = await LoadScriptAsync(bus, scriptPath);
            if (scriptId < 0)
            {
                throw new InvalidOperationException("KWin refused to load the script.");
            }

            await RunScriptAsync(bus, scriptId);
            IsFollowing = true;
            logger.LogInformation("[KWin] Following the focused window.");
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "[KWin] Could not follow the focused window, falling back to X11.");
            Stop();
        }
        finally
        {
            // KWin reads the script when loading it.
            File.Delete(scriptPath);
        }
    }

    ValueTask IPathMethodHandler.HandleMethodAsync(MethodContext context)
    {
        var request = context.Request;
        var isWindow = request.MemberAsString == MethodName && request.SignatureAsString == "sss";
        var isCursor = request.MemberAsString == CursorMethodName && request.SignatureAsString == "b";
        if (request.InterfaceAsString != InterfaceName || (!isWindow && !isCursor))
        {
            context.ReplyUnknownMethodError();
            return default;
        }

        if (request.SenderAsString != kwinName)
        {
            context.ReplyError("org.freedesktop.DBus.Error.AccessDenied", "Only KWin may report the focused window.");
            return default;
        }

        var reader = request.GetBodyReader();
        if (isCursor)
        {
            isCursorOverInventory = reader.ReadBool();
            Reply(context);
            return default;
        }

        var windowClass = reader.ReadString();
        var title = reader.ReadString();
        _ = long.TryParse(reader.ReadString(), out var processId);

        activeWindow = new KWinActiveWindow(windowClass, title, processId);
        logger.LogDebug("[KWin] Focused window: {Class}.", windowClass);

        try
        {
            ActiveWindowChanged?.Invoke();
        }
        catch (Exception e)
        {
            logger.LogError(e, "[KWin] Error handling the focused window.");
        }

        Reply(context);
        return default;
    }

    private static void Reply(MethodContext context)
    {
        if (!context.NoReplyExpected)
        {
            using var writer = context.CreateReplyWriter(null);
            context.Reply(writer.CreateMessage());
        }
    }

    private static Task<string> GetNameOwnerAsync(DBusConnection bus, string name)
    {
        using var writer = bus.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: "org.freedesktop.DBus", path: "/org/freedesktop/DBus", @interface: "org.freedesktop.DBus", member: "GetNameOwner", signature: "s");
        writer.WriteString(name);
        return bus.CallMethodAsync(writer.CreateMessage(), (message, _) => message.GetBodyReader().ReadString());
    }

    private static Task<int> LoadScriptAsync(DBusConnection bus, string path)
    {
        using var writer = bus.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: KWinService, path: "/Scripting", @interface: "org.kde.kwin.Scripting", member: "loadScript", signature: "ss");
        writer.WriteString(path);
        writer.WriteString(ScriptName);
        return bus.CallMethodAsync(writer.CreateMessage(), (message, _) => message.GetBodyReader().ReadInt32());
    }

    private static Task RunScriptAsync(DBusConnection bus, int scriptId)
    {
        using var writer = bus.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: KWinService, path: $"/Scripting/Script{scriptId}", @interface: "org.kde.kwin.Script", member: "run");
        return bus.CallMethodAsync(writer.CreateMessage());
    }

    private static Task UnloadScriptAsync(DBusConnection bus)
    {
        using var writer = bus.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: KWinService, path: "/Scripting", @interface: "org.kde.kwin.Scripting", member: "unloadScript", signature: "s");
        writer.WriteString(ScriptName);
        return bus.CallMethodAsync(writer.CreateMessage());
    }

    /// <summary>
    /// Unloads the KWin script, so it stops calling a Sidekick that is gone.
    /// </summary>
    public void Dispose() => Stop();

    private void Stop()
    {
        IsFollowing = false;
        var bus = Interlocked.Exchange(ref connection, null);
        if (bus == null)
        {
            return;
        }

        try
        {
            UnloadScriptAsync(bus).Wait(TimeSpan.FromSeconds(1));
        }
        catch (Exception e)
        {
            logger.LogDebug(e, "[KWin] Could not unload the script.");
        }

        bus.Dispose();
        activeWindow = null;
        isCursorOverInventory = false;
    }
}
