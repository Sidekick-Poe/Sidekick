using Moq;
using Sidekick.Common.Settings;
using Sidekick.Game.Enums;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Properties.Definitions;
using Xunit;

namespace Sidekick.Game.Parser.Tests.Filters.AutoSelect;

/// <summary>
///     Verifies the default auto select rules of the item level filter. Normal items get their item level auto selected at any item level,
///     while other rarities keep requiring the high item level threshold. Maps stay excluded because they are priced by tier.
/// </summary>
public class ItemLevelFilterDefaultAutoSelectTests
{
    private readonly Mock<ISettingsService> settingsService = new();

    /// <summary>
    ///     Normal items below the high item level threshold get their item level auto selected, which is the behavior requested in issue #1470.
    /// </summary>
    [Theory]
    [InlineData(GameType.Poe1, 50)]
    [InlineData(GameType.Poe2, 60)]
    public async Task NormalItemBelowThresholdGetsItemLevelAutoSelected(GameType game, int itemLevel)
    {
        var filter = CreateFilter(game, itemLevel);

        await filter.Initialize(CreateItem(game, Rarity.Normal, itemLevel), settingsService.Object);

        Assert.True(filter.Checked);
        Assert.Equal(itemLevel, filter.Min);
        Assert.Null(filter.Max);
    }

    /// <summary>
    ///     Magic and rare items below the high item level threshold stay unselected, keeping the existing behavior.
    /// </summary>
    [Theory]
    [InlineData(GameType.Poe1, Rarity.Magic, 79)]
    [InlineData(GameType.Poe1, Rarity.Rare, 79)]
    [InlineData(GameType.Poe2, Rarity.Magic, 81)]
    [InlineData(GameType.Poe2, Rarity.Rare, 81)]
    public async Task NonNormalItemBelowThresholdStaysUnselected(GameType game, Rarity rarity, int itemLevel)
    {
        var filter = CreateFilter(game, itemLevel);

        await filter.Initialize(CreateItem(game, rarity, itemLevel), settingsService.Object);

        Assert.False(filter.Checked);
    }

    /// <summary>
    ///     Items at or above the high item level threshold keep being auto selected regardless of rarity.
    /// </summary>
    [Theory]
    [InlineData(GameType.Poe1, Rarity.Normal, 80)]
    [InlineData(GameType.Poe1, Rarity.Magic, 80)]
    [InlineData(GameType.Poe1, Rarity.Rare, 95)]
    [InlineData(GameType.Poe2, Rarity.Normal, 82)]
    [InlineData(GameType.Poe2, Rarity.Magic, 82)]
    [InlineData(GameType.Poe2, Rarity.Rare, 90)]
    public async Task ItemAtOrAboveThresholdGetsItemLevelAutoSelected(GameType game, Rarity rarity, int itemLevel)
    {
        var filter = CreateFilter(game, itemLevel);

        await filter.Initialize(CreateItem(game, rarity, itemLevel), settingsService.Object);

        Assert.True(filter.Checked);
        Assert.Equal(itemLevel, filter.Min);
        Assert.Null(filter.Max);
    }

    /// <summary>
    ///     Maps are priced by tier, so their item level is never auto selected even for normal rarity.
    /// </summary>
    [Theory]
    [InlineData(GameType.Poe1, 90, 5)]
    [InlineData(GameType.Poe2, 95, 10)]
    public async Task NormalMapStaysUnselected(GameType game, int itemLevel, int mapTier)
    {
        var filter = CreateFilter(game, itemLevel);

        await filter.Initialize(CreateItem(game, Rarity.Normal, itemLevel, mapTier), settingsService.Object);

        Assert.False(filter.Checked);
    }

    private static ItemLevelFilter CreateFilter(GameType game, int itemLevel) => new(game)
    {
        AutoSelectSettingKey = $"Trade_Filter_{nameof(ItemLevelProperty)}_{game}",
        Value = itemLevel,
        NormalizeEnabled = false,
    };

    private static Item CreateItem(GameType game, Rarity rarity, int itemLevel, int mapTier = 0)
    {
        var item = new Item(game, new OriginalText(string.Empty));
        item.Properties.Rarity = rarity;
        item.Properties.ItemLevel = itemLevel;
        item.Properties.MapTier = mapTier;
        return item;
    }
}