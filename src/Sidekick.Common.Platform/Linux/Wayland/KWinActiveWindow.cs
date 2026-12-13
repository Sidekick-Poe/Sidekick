namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// The window that has focus on KDE, as KWin reports it. Unlike the X11 active window, it also covers native Wayland
/// windows.
/// </summary>
/// <param name="WindowClass">The window class, or the app id of a Wayland window, like "steam_app_2694490".</param>
/// <param name="Title">The window title.</param>
/// <param name="ProcessId">The process id, or 0 when KWin doesn't know it.</param>
public sealed record KWinActiveWindow(string WindowClass, string Title, long ProcessId);
