using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Folder;

public class FolderProvider(ILogger<FolderProvider> logger) : IFolderProvider
{
    public void OpenDataFolderPath()
    {
        OpenFolder(SidekickPaths.GetDataFilePath());
    }

    public void OpenFolder(string path)
    {
        try
        {
            Start(path);
        }
        catch (Exception e)
        {
            logger.LogError(e, "[Folder] Failed to open the folder {Path}.", path);
        }
    }

    /// <summary>
    /// Opens the folder in the default file manager. Linux overrides this, so the file manager doesn't inherit the AppImage's bundled libraries.
    /// </summary>
    protected virtual void Start(string path)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = path,
            UseShellExecute = true,
            Verb = "open"
        };
        process.Start();
    }
}
