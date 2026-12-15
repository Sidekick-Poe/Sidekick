using Sidekick.Common.Initialization;
using Sidekick.Common.Settings;
using Sidekick.Game.ItemDefinitions;
using Sidekick.Game.Providers.Languages;
namespace Sidekick.Game.Providers;

public class ItemDefinitionProvider(
    DataProvider dataProvider,
    ICurrentGameLanguage currentGameLanguage,
    ISettingsService settingsService,
    BaseItemProvider baseItemProvider,
    NinjaProvider ninjaProvider,
    ScoutProvider scoutProvider
) : IInitializableService
{
    public Dictionary<string, ItemDefinition> InvariantDictionary { get; } = new(StringComparer.Ordinal);

    public List<ItemDefinition> Definitions { get; private set; } = [];
    public List<ItemDefinition> InvariantDefinitions { get; private set; } = [];
    public List<ItemDefinition> UniqueItems { get; private set; } = [];

    public async Task Initialize()
    {
        var game = await settingsService.GetGameAsync();

        Definitions = await dataProvider.Read<List<ItemDefinition>>(game, GameDataType.Items, currentGameLanguage.Language);
        AssignBaseItems(Definitions);
        AssignNinjaExchangeItems(Definitions);
        AssignNinjaStashItems(Definitions);
        AssignScoutItems(Definitions);

        if (currentGameLanguage.IsEnglish())
        {
            InvariantDefinitions = Definitions;
        }
        else
        {
            InvariantDefinitions = await dataProvider.Read<List<ItemDefinition>>(game, GameDataType.Items, currentGameLanguage.InvariantLanguage);
            AssignBaseItems(InvariantDefinitions);
            AssignNinjaExchangeItems(InvariantDefinitions);
            AssignNinjaStashItems(InvariantDefinitions);
            AssignScoutItems(InvariantDefinitions);
        }

        UniqueItems = Definitions.Where(x => x.IsUnique)
            .OrderByDescending(x => x.Name?.Length ?? 0)
            .ToList();

        InvariantDictionary.Clear();
        foreach (var definition in InvariantDefinitions)
        {
            if (definition.UniqueIds != null)
            {
                foreach (var key in definition.UniqueIds)
                {
                    InvariantDictionary.TryAdd(key, definition);
                }
            }

            if (definition.BaseItemIds != null)
            {
                foreach (var key in definition.BaseItemIds)
                {
                    InvariantDictionary.TryAdd(key, definition);
                }
            }

            if (definition.TradeStaticId != null)
            {
                InvariantDictionary.TryAdd(definition.TradeStaticId, definition);
            }
        }

        return;

        void AssignBaseItems(List<ItemDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition.BaseItemIds == null) continue;
                definition.BaseItems = definition.BaseItemIds
                    .Select(x => baseItemProvider.Dictionary.GetValueOrDefault(x))
                    .Where(x => x != null)
                    .ToList()!;
            }
        }

        void AssignNinjaExchangeItems(List<ItemDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition.NinjaExchangeItemIds == null) continue;
                definition.NinjaExchangeItems =
                [
                    .. definition.NinjaExchangeItemIds
                        .SelectMany(x =>
                        {
                            if (ninjaProvider.ExchangeItems.TryGetValue(x, out var value)) return value;
                            return [];
                        }),
                ];
            }
        }

        void AssignNinjaStashItems(List<ItemDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition.NinjaStashItemIds == null) continue;
                definition.NinjaStashItems =
                [
                    .. definition.NinjaStashItemIds
                        .SelectMany(x =>
                        {
                            if (ninjaProvider.StashItems.TryGetValue(x, out var value)) return value;
                            return [];
                        }),
                ];
            }
        }

        void AssignScoutItems(List<ItemDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition.ScoutItemIds == null) continue;
                definition.ScoutItems = definition.ScoutItemIds
                    .Select(x => scoutProvider.Items.GetValueOrDefault(x))
                    .Where(x => x != null)
                    .ToList()!;
            }
        }
    }
}
