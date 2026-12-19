using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Properties.Definitions;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class BodyArmourParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public async Task CarcassJack()
    {
        var actual = parser.ParseItem(@"Item Class: Body Armours
Rarity: Unique
Carcass Jack
Varnished Coat
--------
Quality: +20% (augmented)
Evasion Rating: 960 (augmented)
Energy Shield: 186 (augmented)
--------
Requirements:
Level: 70
Str: 68
Dex: 96
Int: 111
--------
Sockets: B-B-R-B-B-B
--------
Item Level: 81
--------
128% increased Evasion and Energy Shield
+55 to maximum Life
+12% to all Elemental Resistances
44% increased Area of Effect
47% increased Area Damage
Extra gore
--------
""...The discomfort shown by the others is amusing, but none
can deny that my work has made quite the splash...""
- Maligaro's Journal
");

        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Carcass Jack", actual.TradeItem?.Name);
        Assert.Equal("Varnished Coat", actual.TradeItem?.Type);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(960, actual.Properties.EvasionRating);
        Assert.Equal(186, actual.Properties.EnergyShield);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Red),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(81, actual.Properties.ItemLevel);
        Assert.Equal(70, actual.Properties.RequiresLevel);
        Assert.Equal(68, actual.Properties.RequiresStrength);
        Assert.Equal(96, actual.Properties.RequiresDexterity);
        Assert.Equal(111, actual.Properties.RequiresIntelligence);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EvasionRating), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Evasion and Energy Shield (Local)", 128);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to maximum Life", 55);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+#% to all Elemental Resistances", 12);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Area of Effect", 44);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Area Damage", 47);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Extra gore");

        var filters = await fixture.GetPropertyFilters(actual);
        Assert.Equal(15, filters.Count);
        var index = -1;
        Assert.IsType<UniqueRarityFilter>(filters[++index]);
        Assert.IsType<QualityFilter>(filters[++index]);
        Assert.IsType<EvasionRatingFilter>(filters[++index]);
        Assert.IsType<EnergyShieldFilter>(filters[++index]);
        Assert.IsType<ItemLevelFilter>(filters[++index]);
        Assert.IsType<Poe1SocketCountFilter>(filters[++index]);
        Assert.IsType<SocketLinkFilter>(filters[++index]);
        Assert.Equal(6, ((SocketLinkFilter)filters[index]).Value);
        Assert.IsType<RequiresLevelFilter>(filters[++index]);
        Assert.IsType<RequiresStrengthFilter>(filters[++index]);
        Assert.IsType<RequiresDexterityFilter>(filters[++index]);
        Assert.IsType<RequiresIntelligenceFilter>(filters[++index]);
        Assert.IsType<CorruptedFilter>(filters[++index]);
        Assert.IsType<TwiceCorruptedFilter>(filters[++index]);
        Assert.IsType<FoulbornFilter>(filters[++index]);
        Assert.IsType<UnidentifiedFilter>(filters[++index]);
    }

    [Fact]
    public void DaressosDefiance()
    {
        var actual = parser.ParseItem(@"Item Class: Body Armours
Rarity: Unique
Daresso's Defiance
Full Dragonscale
--------
Armour: 1260 (augmented)
Evasion Rating: 1000 (augmented)
--------
Requirements:
Level: 63
Str: 115
Dex: 94
--------
Sockets: G-R-G
--------
Item Level: 74
--------
168% increased Armour and Evasion
+65 to maximum Life
0.55% of Physical Attack Damage Leeched as Life
6% chance to Dodge Attack Hits
You lose all Endurance Charges when Hit
You gain an Endurance Charge on Kill
You gain Onslaught for 5 seconds per Endurance Charge when Hit
67% increased Onslaught Effect
--------
""When your back is against the wall,
And your opponent is bleeding you dry,
There is only one appropriate response:
Unbridled, overwhelming violence.""
- Daresso, the Sword King
--------
Note: ~price 2 chaos
");

        Assert.Equal(ItemClass.BodyArmour, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Daresso's Defiance", actual.TradeItem?.Name);
        Assert.Equal("Full Dragonscale", actual.TradeItem?.Type);
        Assert.Equal(1260, actual.Properties.Armour);
        Assert.Equal(1000, actual.Properties.EvasionRating);
        Assert.Equal(63, actual.Properties.RequiresLevel);
        Assert.Equal(115, actual.Properties.RequiresStrength);
        Assert.Equal(94, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Green),
            (0, SocketColour.Red),
            (0, SocketColour.Green),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(74, actual.Properties.ItemLevel);
    }

    [Fact]
    public void SkinoftheLoyal()
    {
        var actual = parser.ParseItem(@"Item Class: Body Armours
Rarity: Unique
Foulborn Skin of the Loyal
Simple Robe
--------
Sockets: R-B-R-R-R-B 
--------
Item Level: 74
--------
Sockets cannot be modified
100% increased Global Defences
+20% to Quality of Socketed Gems (mutated)
--------
We happily give our limbs.
A net woven to keep safe the bones of the Lords.
");

        Assert.Equal(ItemClass.BodyArmour, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Simple Robe", actual.TradeItem?.Type);
        Assert.Equal("Skin of the Loyal", actual.TradeItem?.Name);
        Assert.Equal("Foulborn Skin of the Loyal", actual.Name);
        Assert.True(actual.Properties.Foulborn);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.Blue),
            (0, SocketColour.Red),
            (0, SocketColour.Red),
            (0, SocketColour.Red),
            (0, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(74, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Mutated, "+#% to Quality of Socketed Gems", 20);
    }

    [Fact]
    public void TempestSanctuary()
    {
        var actual = parser.ParseItem(@"Rarity: Rare
Tempest Sanctuary
Sacred Chainmail
--------
Item Level: 86
--------
Quality: +20%
Armour: 985
Energy Shield: 198
--------
Requirements:
Level: 84
Str: 173
Int: 173
--------
Sockets: B-B-B-B-B-R
--------
--------
5% Chance to Block Attack Damage (implicit)
17% increased Lightning Damage (implicit)
--------
+73 to maximum Mana (fractured)
+148 to maximum Life
+47% to Lightning Resistance
+32% to Chaos Resistance
7% additional Physical Damage Reduction
7% increased maximum Life (crafted)
8% increased maximum Mana (crafted)
--------
Fractured Item
");

        Assert.Equal(ItemClass.BodyArmour, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Sacred Chainmail", actual.TradeItem?.Type);

        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(985, actual.Properties.Armour);
        Assert.Equal(198, actual.Properties.EnergyShield);
        Assert.Equal(86, actual.Properties.ItemLevel);
        Assert.Equal(84, actual.Properties.RequiresLevel);
        Assert.Equal(173, actual.Properties.RequiresStrength);
        Assert.Equal(173, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Red),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(985, actual.Properties.ArmourWithQuality);
        Assert.True(actual.Properties.Fractured);
    }

    [Fact]
    public void Ghostwrithe()
    {
        var actual = parser.ParseItem(@"Item Class: Body Armours
Rarity: Unique
Foulborn Ghostwrithe
Silken Vest
--------
Quality: +20% (augmented)
Energy Shield: 160 (augmented)
--------
Requirements:
Level: 11
Int: 37
--------
Sockets: B-B-B-B-B-B 
--------
Item Level: 83
--------
+101 to maximum Energy Shield
+79 to maximum Life
50% of Chaos Damage taken Recouped as Life (mutated)
Your Maximum Energy Shield is Equal to 40% of Your Maximum Life (mutated)
--------
Faith springs abundant at the edge of death.
--------
Note: ~b/o 400 chaos
");

        Assert.Equal(ItemClass.BodyArmour, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Ghostwrithe", actual.TradeItem?.Name);
        Assert.Equal("Silken Vest", actual.TradeItem?.Type);
        Assert.True(actual.Properties.Foulborn);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(160, actual.Properties.EnergyShield);
        Assert.Equal(11, actual.Properties.RequiresLevel);
        Assert.Equal(37, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);
        actual.AssertHasNinjaStash("foulborn-ghostwrithe-chaos-recoup-life-to-shield-silken-vest-6l");
    }
}
