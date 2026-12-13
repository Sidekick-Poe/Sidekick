using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Sidekick.Common;
using Sidekick.Common.Debugging;
using Sidekick.Common.Exceptions;
using Sidekick.Game.Enums;
using Sidekick.Game.Providers.Languages;
namespace Sidekick.Game.Providers;

public class DataProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        },
    };

    public string DataDirectory { get; }

    public DataProvider(IOptions<SidekickConfiguration> configuration, DebugService debugService)
    {
        DataDirectory = GetDataDirectory();

        return;

        string GetDataDirectory()
        {
            if (debugService.IsDeveloperMode || configuration.Value.ApplicationType == SidekickApplicationType.Test)
            {
                var solutionDirectory = FindSolutionDirectory();
                if (!string.IsNullOrEmpty(solutionDirectory))
                {
                    return $"{solutionDirectory}/data";
                }
            }

            return Path.Combine(AppContext.BaseDirectory, "_data");
        }

        string? FindSolutionDirectory(string? startDirectory = null)
        {
            var dir = new DirectoryInfo(startDirectory ?? AppContext.BaseDirectory);

            while (dir != null)
            {
                var sln = dir.EnumerateFiles("*.slnx", SearchOption.TopDirectoryOnly)
                    .Concat(dir.EnumerateFiles("*.sln", SearchOption.TopDirectoryOnly))
                    .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault();

                if (sln != null)
                    return sln.DirectoryName;

                dir = dir.Parent;
            }

            return null;
        }
    }

    public async Task<TResult> Read<TResult>(GameType game, GameDataType type, IGameLanguage language)
        where TResult : class
    {
        var filePath = GetFilePath(game, type, language.Code);
        Directory.CreateDirectory(DataDirectory);

        var path = Path.Combine(DataDirectory, filePath);
        if (!File.Exists(path)) throw new SidekickException($"The data file does not exist. {filePath}");

        await using var fileStream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<TResult>(fileStream, JsonOptions)
               ?? throw new SidekickException("The data file could not be read successfully.");
    }

    private string GetFilePath(GameType game, GameDataType type, string languageCode)
    {
        return game.GetValueAttribute() + "/" + string.Format(type.GetValueAttribute(), languageCode);
    }
}
