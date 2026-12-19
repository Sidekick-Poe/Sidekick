using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Tmds.DBus.Protocol;

namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// Registers keys as KDE global shortcuts. KWin keeps those from every window, also from a game in Proton's Wayland
/// mode, which X11 key grabs can't do. KDE keeps a shortcut when its owner crashes, so the script of
/// <see cref="KWinFocusWatcher"/> removes them on every focus change and when a Sidekick window opens or closes.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public sealed class KdeShortcuts(ILogger<KdeShortcuts> logger) : IDisposable
{
    /// <summary>
    /// The name KDE groups the shortcuts under.
    /// </summary>
    public const string Component = "sidekick";

    /// <summary>
    /// The name of each shortcut, followed by its number.
    /// </summary>
    public const string ActionPrefix = "hotkey-";

    /// <summary>
    /// The KWin script can't ask which shortcuts exist, so they use a fixed set of names.
    /// </summary>
    public const int MaxShortcuts = 12;

    private const string Service = "org.kde.kglobalaccel";

    /// <summary>
    /// SetPresent (the shortcut is active) and NoAutoloading (use these keys instead of the ones KDE saved).
    /// </summary>
    private const uint SetShortcutFlags = 2 | 4;

    private readonly SemaphoreSlim updating = new(1, 1);

    private DBusConnection? connection;

    private volatile string[] registered = [];

    /// <summary>
    /// Gets the hotkeys KDE blocks right now.
    /// </summary>
    public IReadOnlyCollection<string> Registered => registered;

    /// <summary>
    /// Connects to the session bus.
    /// </summary>
    /// <param name="onPressed">Gets the hotkey each time a registered one is pressed, on the session bus thread. It must
    /// not throw: that would close the connection.</param>
    public async Task ConnectAsync(Action<string> onPressed)
    {
        var bus = new DBusConnection(DBusAddress.Session!);
        connection = bus;
        await bus.ConnectAsync();
        var rule = new MatchRule
        {
            Type = MessageType.Signal,
            Sender = Service,
            Path = $"/component/{Component}",
            Interface = "org.kde.kglobalaccel.Component",
            Member = "globalShortcutPressed",
        };
        await bus.AddMatchAsync(
            rule,
            static (message, _) =>
            {
                var reader = message.GetBodyReader();
                reader.ReadString();
                return reader.ReadString();
            },
            (Notification<string> notification) =>
            {
                if (notification.HasValue && FindHotkey(notification.Value, registered) is { } hotkey)
                {
                    onPressed(hotkey);
                }
            },
            emitOnCapturedContext: false,
            ObserverFlags.None);
    }

    /// <summary>
    /// Gets the hotkey of a pressed shortcut, or null when it isn't registered anymore, like right after a release.
    /// </summary>
    /// <param name="action">The name of the pressed shortcut, like "hotkey-0".</param>
    /// <param name="hotkeys">The registered hotkeys.</param>
    internal static string? FindHotkey(string action, string[] hotkeys) =>
        int.TryParse(action.Replace(ActionPrefix, ""), out var index) && index < hotkeys.Length ? hotkeys[index] : null;

    /// <summary>
    /// Replaces the registered hotkeys. The ones the desktop already uses are left out.
    /// </summary>
    /// <param name="getHotkeys">Gets the hotkeys to block by their Qt key codes, or none to release them all. Called once it
    /// is this update's turn, so the last update always uses the latest focused window.</param>
    public async Task SetAsync(Func<IReadOnlyDictionary<int, string>> getHotkeys)
    {
        await updating.WaitAsync();
        try
        {
            var hotkeys = getHotkeys();
            if (connection == null || (registered.Length == 0 && hotkeys.Count == 0))
            {
                return;
            }

            // KDE also reports Sidekick's own keys as taken, so these go first.
            await ReleaseAsync();
            foreach (var (key, hotkey) in hotkeys)
            {
                if (registered.Length == MaxShortcuts || !await IsAvailableAsync(key))
                {
                    logger.LogDebug("[KdeShortcuts] Not blocking {Hotkey}: KDE already uses it, or there are too many hotkeys.", hotkey);
                    continue;
                }

                string[] action = [Component, ActionPrefix + registered.Length, "Sidekick", hotkey];

                // Set before KDE knows the key, so a press always finds its hotkey.
                registered = [.. registered, hotkey];
                await CallAsync("doRegister", action);
                await SetShortcutAsync(action, key);
            }

            logger.LogDebug("[KdeShortcuts] Blocked hotkeys: {Hotkeys}.", string.Join(", ", registered));
        }
        finally
        {
            updating.Release();
        }
    }

    /// <summary>
    /// Releases every name and not only the registered ones, since a crashed or a second Sidekick can have left some. The
    /// hotkeys stay known until they are all gone, so they keep working when KDE fails to release one.
    /// </summary>
    private async Task ReleaseAsync()
    {
        for (var i = 0; i < MaxShortcuts; i++)
        {
            await UnregisterAsync(i);
        }

        registered = [];
    }

    private Task CallAsync(string member, string[] action)
    {
        using var writer = connection!.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: Service, path: "/kglobalaccel", @interface: "org.kde.KGlobalAccel", member: member, signature: "as");
        writer.WriteArray(action);
        return connection.CallMethodAsync(writer.CreateMessage());
    }

    private Task SetShortcutAsync(string[] action, int key)
    {
        using var writer = connection!.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: Service, path: "/kglobalaccel", @interface: "org.kde.KGlobalAccel", member: "setShortcut", signature: "asaiu");
        writer.WriteArray(action);
        writer.WriteArray(new[] { key });
        writer.WriteUInt32(SetShortcutFlags);
        return connection.CallMethodAsync(writer.CreateMessage());
    }

    private Task<bool> IsAvailableAsync(int key)
    {
        using var writer = connection!.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: Service, path: "/kglobalaccel", @interface: "org.kde.KGlobalAccel", member: "isGlobalShortcutAvailable", signature: "is");
        writer.WriteInt32(key);
        writer.WriteString(Component);
        return connection.CallMethodAsync(writer.CreateMessage(), (message, _) => message.GetBodyReader().ReadBool());
    }

    private Task UnregisterAsync(int index)
    {
        using var writer = connection!.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: Service, path: "/kglobalaccel", @interface: "org.kde.KGlobalAccel", member: "unregister", signature: "ss");
        writer.WriteString(Component);
        writer.WriteString(ActionPrefix + index);
        return connection.CallMethodAsync(writer.CreateMessage());
    }

    /// <summary>
    /// Releases the hotkeys, so nothing stays in KDE's settings.
    /// </summary>
    public void Dispose()
    {
        if (connection == null)
        {
            return;
        }

        try
        {
            // Sidekick closes on the UI thread, which can't continue the calls while it waits here.
            Task.Run(async () =>
            {
                // The semaphore stays taken, so a late focus change can't block the hotkeys again.
                await updating.WaitAsync();
                await ReleaseAsync();
            }).Wait(TimeSpan.FromSeconds(1));
        }
        catch (Exception e)
        {
            logger.LogDebug(e, "[KdeShortcuts] Could not release the hotkeys.");
        }

        connection.Dispose();
        connection = null;
    }
}
