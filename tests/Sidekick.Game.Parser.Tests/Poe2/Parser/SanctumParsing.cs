using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe2.Parser;

[Collection(Collections.Poe2EnglishFixture)]
public class SanctumParsing(Poe2EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void SwiftUrnRelicofLearning()
    {
        var actual = parser.ParseItem(
            @"Item Class: Relics
Rarity: Magic
Swift Urn Relic of Learning
--------
Item Level: 77
--------
{ Prefix Modifier ""Swift"" (Tier: 2) }
6(5-6)% increased Movement Speed
{ Suffix Modifier ""of Learning"" (Tier: 2) }
13(11-15)% increased quantity of Relics dropped by Monsters
--------
Place this item on the Relic Altar at the start of the Trial of the Sekhemas
");

        Assert.Equal(ItemClass.SanctumRelic, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Urn Relic", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(77, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Movement Speed", 6);
        fixture.AssertHasStat(actual, StatCategory.Sanctum, "#% increased quantity of Relics dropped by Monsters", 13);
    }

    [Fact]
    public void RevitalisingUrnRelicofFlowing()
    {
        var actual = parser.ParseItem(
            @"Item Class: Relics
Rarity: Magic
Revitalising Urn Relic of Flowing
--------
Item Level: 22
--------
Fountains have 6% chance to grant double Sacred Water
9% increased Honour restored
--------
Place this item on the Relic Altar at the start of the Trial of the Sekhemas
");

        Assert.Equal(ItemClass.SanctumRelic, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Urn Relic", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(22, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Sanctum, "Fountains have #% chance to grant double Sacred Water", 6);
        fixture.AssertHasStat(actual, StatCategory.Sanctum, "#% increased Honour restored", 9);
    }

    [Fact]
    public void LayeredUrnRelicofEluding()
    {
        var actual = parser.ParseItem(
            @"Item Class: Relics
Rarity: Magic
Layered Urn Relic of Eluding
--------
Item Level: 80
--------
+0.7 metres to Dodge Roll distance
--------
Place this item on the Relic Altar at the start of the Trial of the Sekhemas");

        Assert.Equal(ItemClass.SanctumRelic, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Urn Relic", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(80, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "# metre to Dodge Roll distance", 0.7);
    }
}
