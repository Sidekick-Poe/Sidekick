namespace Sidekick.Common.Platform;

public interface IFolderProvider
{
    /// <summary>
    /// Opens the folder where the data files are stored.
    ///
    /// <para>Windows: C:\Users\___\AppData\Roaming</para>
    /// <para>Linux: /home/___/.config</para>
    /// <para>macOS: /Users/___/Library/Application Support</para>
    /// </summary>
    void OpenDataFolderPath();

    void OpenFolder(string path);
}
