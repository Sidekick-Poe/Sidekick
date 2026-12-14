using System.Reflection;

namespace Sidekick.Common;

/// <summary>
///     Configuration class for the application.
/// </summary>
public class SidekickConfiguration
{
    /// <summary>
    ///     Gets or sets a list of initializable services.
    /// </summary>
    public List<Type> InitializableServices { get; } = new();

    /// <summary>
    ///     Gets or sets a list of modules.
    /// </summary>
    public List<Assembly> Modules { get; } = new();

    /// <summary>
    ///     The list of input handlers handled by this application
    /// </summary>
    public List<Type> InputHandlers { get; } = new();

    public Dictionary<string, object> DefaultSettings { get; } = new();

    public SidekickApplicationType ApplicationType { get; set; }
}