using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe2.Parser;

[Collection(Collections.Poe2EnglishFixture)]
public class CurrencyParsing(Poe2EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void EssenceofEnhancement()
    {
        var actual = parser.ParseItem(
            @"Item Class: Stackable Currency
Rarity: Currency
Essence of Enhancement
--------
Stack Size: 1/10
--------
Upgrades a normal item to Magic with one Defence modifier
--------
Right click this item then left click a normal item to apply it.
");

        Assert.Equal(ItemClass.Unknown, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Currency, actual.Properties.Rarity);
        Assert.Equal("Essence of Enhancement", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
    }

    [Fact]
    public void SwiftAlloy()
    {
        var actual = parser.ParseItem(
            @"Item Class: Stackable Currency
Rarity: Currency
Swift Alloy
--------
Stack Size: 6/10
--------
Removes a random modifier and augments a Rare item with a new guaranteed modifier
Gloves: (9-12)% increased Cast Speed
Ring: (7-9)% increased Attack Speed
Belt: Flasks gain (0.75-1) charges per Second
Shield or Focus: (30-49)% increased Totem Placement speed
--------
Right click this item then left click a Rare item to apply it.
Shift click to unstack.");

        Assert.Equal(ItemClass.Unknown, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Currency, actual.Properties.Rarity);
        Assert.Equal("Swift Alloy", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
    }

    [Fact]
    public void ProsperosCoinStoneSkin()
    {
        var actual = parser.ParseItem(
            @"Item Class: Coin
Rarity: Magic
 Prospero's Coin - Stone Skin
--------
Item Level: 74
--------
{ Prefix Modifier """" (Tier: 2) — Damage, Physical }
You can apply +3(2-3) Maximum Impales on targets
{ Suffix Modifier ""- Stone Skin"" (Tier: 1) }
17(16-24)% more Armour from Equipped Body Armour
--------
Corrupted");

        Assert.Null(actual.ItemClass?.Name);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Prospero's Coin", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(74, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Corrupted);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "You can apply # Maximum Impales on targets", 3);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% more Armour from Equipped Body Armour", 17);
    }

}
