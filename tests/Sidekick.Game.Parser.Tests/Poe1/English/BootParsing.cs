using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class BootParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void InvasionTrack()
    {
        var actual = parser.ParseItem(@"Item Class: Boots
Rarity: Rare
Invasion Track
Iron Greaves
--------
Armour: 6
--------
Sockets: B B
--------
Item Level: 2
--------
10% increased Movement Speed (fractured)
+5 to maximum Life
Regenerate 1.9 Life per second
+8% to Cold Resistance
--------
Fractured Item
");

        Assert.Equal(ItemClass.Boots, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Iron Greaves", actual.TradeItem?.Type);
        Assert.Equal(6, actual.Properties.Armour);
        Assert.Equal(new[] { (0, SocketColour.Blue), (1, SocketColour.Blue) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(2, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Fractured);

        fixture.AssertHasStat(actual, StatCategory.Fractured, "#% increased Movement Speed", 10);
    }

    [Fact]
    public void BubonicTrail()
    {
        var actual = parser.ParseItem(@"Item Class: Boots
Rarity: Unique
Bubonic Trail
Murder Boots
--------
Evasion Rating: 185
Energy Shield: 17
--------
Requirements:
Level: 69
Dex: 82
Int: 42
--------
Sockets: G-G A
--------
Item Level: 84
--------
Has 1 Abyssal Socket
Triggers Level 20 Death Walk when Equipped
6% increased maximum Life
30% increased Movement Speed
10% increased Damage for each type of Abyss Jewel affecting you
--------
Even the dead serve the Lightless.
");

        Assert.Equal(ItemClass.Boots, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Bubonic Trail", actual.TradeItem?.Name);
        Assert.Equal("Murder Boots", actual.TradeItem?.Type);
        Assert.Equal(185, actual.Properties.EvasionRating);
        Assert.Equal(17, actual.Properties.EnergyShield);
        Assert.Equal(69, actual.Properties.RequiresLevel);
        Assert.Equal(82, actual.Properties.RequiresDexterity);
        Assert.Equal(42, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.Green),
            (0, SocketColour.Green),
            (1, SocketColour.Abyss),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(84, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Has # Abyssal Sockets", 1);
    }

    [Fact]
    public void SorcererBoots()
    {
        var actual = parser.ParseItem(@"Item Class: Boots
Rarity: Normal
Sorcerer Boots
--------
Energy Shield: 54
Memory Strands: 61
--------
Requirements:
Level: 67
Int: 123
--------
Sockets: B-B B 
--------
Item Level: 83
");

        Assert.Equal(ItemClass.Boots, actual.ItemClass.Type);
        Assert.Equal(Rarity.Normal, actual.Properties.Rarity);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal("Sorcerer Boots", actual.TradeItem?.Type);

        Assert.Equal(54, actual.Properties.EnergyShield);
        Assert.Equal(61, actual.Properties.MemoryStrands);
        Assert.Equal(67, actual.Properties.RequiresLevel);
        Assert.Equal(123, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (1, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);
    }
}
