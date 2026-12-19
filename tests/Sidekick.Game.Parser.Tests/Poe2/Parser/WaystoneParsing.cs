using System.Text.Json;
using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Properties.Definitions;
using Sidekick.Game.Parser.Trade.Requests;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe2.Parser;

[Collection(Collections.Poe2EnglishFixture)]
public class WaystoneParsing(Poe2EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void ForsakenBearings()
    {
        var actual = parser.ParseItem(
        @"Item Class: Waystones
Rarity: Rare
Forsaken Bearings
Waystone (Tier 1)
--------
Waystone Tier: 1
Revives Available: 2 (augmented)
Monster Pack Size: +12% (augmented)
Magic Monsters: +30% (augmented)
Rare Monsters: +28% (augmented)
Item Rarity: +18% (augmented)
Waystone Drop Chance: +70% (augmented)
--------
Item Level: 66
--------
19% increased Monster Damage
14% increased Monster Movement Speed
14% increased Monster Attack Speed
11% increased Monster Cast Speed
Monsters have 30% increased Ailment Threshold
Monsters have 75% increased Freeze Buildup
Monsters inflict 75% increased Flammability Magnitude
Monsters have 75% increased Shock Chance
Monsters have 35% increased Stun Threshold
--------
Can be used in a Map Device, allowing you to enter a Map. Waystones can only be used once.
");

        Assert.Equal(ItemClass.Map, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Waystone (Tier 1)", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(66, actual.Properties.ItemLevel);
        Assert.Equal(1, actual.Properties.MapTier);

        Assert.Equal(2, actual.Properties.RevivesAvailable);
        // Assert.Equal(12, actual.Properties.MonsterPackSize); (Old label)
        Assert.Equal(30, actual.Properties.MagicMonsters);
        Assert.Equal(28, actual.Properties.RareMonsters);
        Assert.Equal(18, actual.Properties.ItemRarity);
        Assert.Equal(70, actual.Properties.WaystoneDropChance);
    }

    [Fact]
    public void PutridNavigation()
    {
        var actual = parser.ParseItem(
        @"Item Class: Waystones
Rarity: Rare
Putrid Navigation
Waystone (Tier 13)
--------
Waystone Tier: 13
Revives Available: 1 (augmented)
Monster Pack Size: +10% (augmented)
Magic Monsters: +33% (augmented)
Rare Monsters: +25% (augmented)
Item Rarity: +38% (augmented)
Waystone Drop Chance: +70% (augmented)
--------
Item Level: 80
--------
Area has patches of Ignited Ground
33% increased number of Magic Monsters
25% increased number of Rare Monsters
Monsters have 276% increased Critical Hit Chance
+30% to Monster Critical Damage Bonus
50% less effect of Curses on Monsters
Players have 40% less Recovery Rate of Life and Energy Shield
Rare Monsters have 1 additional Modifier
--------
Can be used in a Map Device, allowing you to enter a Map. Waystones can only be used once.
");

        Assert.Equal(ItemClass.Map, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Waystone (Tier 13)", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(80, actual.Properties.ItemLevel);
        Assert.Equal(13, actual.Properties.MapTier);

        Assert.Equal(1, actual.Properties.RevivesAvailable);
        // Assert.Equal(10, actual.Properties.MonsterPackSize); (Old label)
        Assert.Equal(33, actual.Properties.MagicMonsters);
        Assert.Equal(25, actual.Properties.RareMonsters);
        Assert.Equal(38, actual.Properties.ItemRarity);
        Assert.Equal(70, actual.Properties.WaystoneDropChance);
    }

    [Fact]
    public void BarrenResolve()
    {
        var actual = parser.ParseItem(
        @"Item Class: Waystones
Rarity: Rare
Barren Resolve
Waystone (Tier 15)
--------
Revives Available: 0 (augmented)
Item Rarity: +26% (augmented)
Pack Size: +22% (augmented)
Monster Effectiveness: +42% (augmented)
Waystone Drop Chance: +100% (augmented)
--------
Item Level: 81
--------
{ Prefix Modifier ""Infernal"" (Tier: 1) }
Monsters deal 16(15-19)% of Damage as Extra Fire
{ Prefix Modifier ""Precise"" (Tier: 1) }
Monsters have 40(30-40)% increased Accuracy Rating
{ Prefix Modifier ""Puncturing"" (Tier: 1) }
Monsters have 20(15-20)% chance to inflict Bleeding on Hit
{ Prefix Modifier ""Destructive"" (Tier: 1) }
Monsters have 240(200-240)% increased Critical Hit Chance
Monsters have +22(21-25)% Critical Damage Bonus
{ Suffix Modifier ""of Evasion"" (Tier: 1) }
Monsters are Evasive
{ Suffix Modifier ""of Fatigue"" (Tier: 1) }
Players have 29(30-25)% less Cooldown Recovery Rate
{ Suffix Modifier ""of the Unwavering"" (Tier: 1) }
Monsters have 75(70-79)% increased Ailment Threshold
Monsters have 64(60-69)% increased Stun Threshold
{ Suffix Modifier ""of the Prism"" (Tier: 1) }
+31(30-34)% Monster Elemental Resistances
--------
Can be used in a Map Device, allowing you to enter a Map. Waystones can only be used once.
--------
Corrupted
");

        Assert.Equal(ItemClass.Map, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Waystone (Tier 15)", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(81, actual.Properties.ItemLevel);
        Assert.Equal(15, actual.Properties.MapTier);

        Assert.Equal(0, actual.Properties.RevivesAvailable);
        Assert.Equal(26, actual.Properties.ItemRarity);
        Assert.Equal(22, actual.Properties.MonsterPackSize);
        Assert.Equal(42, actual.Properties.MonsterEffectiveness);
        Assert.Equal(100, actual.Properties.WaystoneDropChance);
        Assert.True(actual.Properties.Corrupted);
    }

    [Fact]
    public async Task BarrenFrontier()
    {
        var actual = parser.ParseItem(
        @"Item Class: Waystones
Rarity: Rare
Barren Frontier
Waystone (Tier 15)
--------
Revives Available: 0 (augmented)
Item Rarity: +40% (augmented)
Monster Rarity: +103% (augmented)
Waystone Drop Chance: +120% (augmented)
--------
Item Level: 81
--------
{ Prefix Modifier ""Tough"" (Tier: 1) }
23(20-25)% more Monster Life
{ Prefix Modifier ""Shattering"" (Tier: 1) }
Monsters Break Armour equal to 26(25-30)% of Physical Damage dealt
{ Prefix Modifier ""Painful"" (Tier: 1) }
18(15-19)% increased Monster Damage
{ Prefix Modifier ""Penetrating"" (Tier: 1) }
Monster Damage Penetrates 14(12-14)% Elemental Resistances
{ Suffix Modifier ""of Enduring"" (Tier: 1) }
Monsters are Armoured
{ Suffix Modifier ""of Obstruction"" (Tier: 1) }
Monsters take 29(26-30)% reduced Extra Damage from Critical Hits
{ Suffix Modifier ""of Buffering"" (Tier: 1) }
Monsters gain 15(12-25)% of maximum Life as Extra maximum Energy Shield
{ Suffix Modifier ""of Overpowering"" (Tier: 1) }
Monster have 106(100-119)% increased Elemental Ailment Application
--------
Can be used in a Map Device, allowing you to enter a Map. Waystones can only be used once.
--------
Corrupted
");

        Assert.Equal(ItemClass.Map, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Waystone (Tier 15)", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(81, actual.Properties.ItemLevel);
        Assert.Equal(15, actual.Properties.MapTier);

        Assert.Equal(0, actual.Properties.RevivesAvailable);
        Assert.Equal(103, actual.Properties.MonsterRarity);
        Assert.Equal(0, actual.Properties.RareMonsters);
        Assert.Equal(40, actual.Properties.ItemRarity);
        Assert.Equal(120, actual.Properties.WaystoneDropChance);
        Assert.True(actual.Properties.Corrupted);

        var filters = await fixture.GetPropertyFilters(actual);
        var filter = Assert.Single(filters.OfType<MonsterRarityFilter>());
        Assert.Equal(103, filter.Value);
        Assert.True(filter.Augmented);

        filter.Checked = true;
        filter.Min = filter.Value;
        var query = new Query();
        filter.PrepareTradeRequest(query, actual);

        var mapFilters = JsonSerializer.Serialize(query.Filters.GetOrCreateMapFilters().Filters);
        Assert.Contains(@"""map_rare_monsters"":{""Option"":null,""Min"":103", mapFilters);
    }
}
