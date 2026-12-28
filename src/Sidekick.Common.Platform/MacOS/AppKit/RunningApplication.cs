namespace Sidekick.Common.Platform.MacOS.AppKit;

/// <summary>
/// An application macOS reports as running.
/// </summary>
/// <param name="ProcessId">The process id.</param>
/// <param name="BundleId">The bundle identifier, or null for a program that is not an app bundle.</param>
public record RunningApplication(int ProcessId, string? BundleId);
