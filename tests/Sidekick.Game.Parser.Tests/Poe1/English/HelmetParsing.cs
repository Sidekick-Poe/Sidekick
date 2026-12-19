using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class HelmetParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void BlightGuardian()
    {
        var actual = parser.ParseItem(@"Item Class: Helmets
Rarity: Rare
Blight Guardian
Hunter Hood
--------
Evasion Rating: 231 (augmented)
--------
Requirements:
Level: 64
Dex: 87
--------
Sockets: G
--------
Item Level: 80
--------
Adds 28 to 51 Fire Damage to Spells
+28 to Evasion Rating
+47 to maximum Life
11% increased Rarity of Items found
+29% to Cold Resistance
You have Shocking Conflux for 3 seconds every 8 seconds
--------
Hunter Item
");

        Assert.Equal(ItemClass.Helmet, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Hunter Hood", actual.TradeItem?.Type);
        Assert.Equal(231, actual.Properties.EvasionRating);
        Assert.Equal(64, actual.Properties.RequiresLevel);
        Assert.Equal(87, actual.Properties.RequiresDexterity);
        Assert.Equal(new[] { (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(80, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.EvasionRating), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "You have Shocking Conflux for 3 seconds every 8 seconds");
        fixture.AssertDoesNotHaveStat(actual, StatCategory.Explicit, "You have Chilling Conflux for 3 seconds every 8 seconds");
    }

    [Fact]
    public void StarkonjasHead()
    {
        var actual = parser.ParseItem(@"Item Class: Helmets
Rarity: Unique
Starkonja's Head
Silken Hood
--------
Evasion Rating: 793 (augmented)
--------
Requirements:
Level: 60
Dex: 138
--------
Sockets: G
--------
Item Level: 63
--------
+53 to Dexterity
50% reduced Damage when on Low Life
10% increased Attack Speed
25% increased Global Critical Strike Chance
124% increased Evasion Rating
+80 to maximum Life
150% increased Global Evasion Rating when on Low Life
--------
There was no hero made out of Starkonja's death,
but merely a long sleep made eternal.
--------
Note: ~price 1 chaos
");

        Assert.Equal(ItemClass.Helmet, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Starkonja's Head", actual.TradeItem?.Name);
        Assert.Equal("Silken Hood", actual.TradeItem?.Type);

        Assert.False(actual.Properties.Unidentified);
        Assert.Equal(63, actual.Properties.ItemLevel);
        Assert.Equal(793, actual.Properties.EvasionRating);
        Assert.Equal(60, actual.Properties.RequiresLevel);
        Assert.Equal(138, actual.Properties.RequiresDexterity);
        Assert.Equal(new[] { (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Contains(nameof(ItemProperties.EvasionRating), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to Dexterity", 53);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Damage when on Low Life", -50);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Attack Speed", 10);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Global Critical Strike Chance", 25);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Evasion Rating", 124);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to maximum Life", 80);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Global Evasion Rating when on Low Life", 150);
    }

    [Fact]
    public void HavocWard()
    {
        var actual = parser.ParseItem(@"Item Class: Helmets
Rarity: Rare
Havoc Ward
Vestigial Secutor Helm
--------
Armour: 164 (augmented)
Evasion Rating: 164 (augmented)
--------
Requirements:
Level: 60
Str: 42
Dex: 42
--------
Sockets: G-W-W 
--------
Item Level: 85
--------
{ Vestigial Implicit Modifier — Elemental, Fire, Lightning, Ailment }
Your Fire Damage can Shock but not Ignite
(Shock increases Damage taken by up to 50%, depending on the amount of Lightning Damage in the hit, for 2 seconds)
--------
{ Prefix Modifier ""Dragon's"" (Tier: 1) — Drop }
23(19-24)% increased Rarity of Items found
{ Prefix Modifier ""Brawler's"" (Tier: 6) — Defences, Armour, Evasion }
35(27-42)% increased Armour and Evasion
{ Prefix Modifier ""Rhino's"" (Tier: 3) — Defences, Armour, Evasion }
31(27-32)% increased Armour and Evasion
12(12-13)% increased Stun and Block Recovery
{ Suffix Modifier ""of Excavation"" (Tier: 1) — Drop }
23(21-26)% increased Rarity of Items found
{ Suffix Modifier ""of the Sniper"" (Tier: 4) — Attack }
+231(166-250) to Accuracy Rating
{ Suffix Modifier ""of the Thunderhead"" (Tier: 5) — Elemental, Lightning, Resistance }
+24(24-29)% to Lightning Resistance
--------
Corrupted
");

        Assert.Equal(ItemClass.Helmet, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal("Secutor Helm", actual.TradeItem?.Type);

        Assert.True(actual.Properties.Corrupted);
        Assert.Equal(85, actual.Properties.ItemLevel);
        Assert.Equal(164, actual.Properties.Armour);
        Assert.Equal(164, actual.Properties.EvasionRating);
        Assert.Equal(0, actual.Properties.EnergyShield);
        Assert.Equal(60, actual.Properties.RequiresLevel);
        Assert.Equal(42, actual.Properties.RequiresStrength);
        Assert.Equal(42, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Green),
            (0, SocketColour.White),
            (0, SocketColour.White),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Contains(nameof(ItemProperties.Armour), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EvasionRating), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Implicit, "Your Fire Damage can Shock but not Ignite");
    }

    [Fact]
    public void TheDarkMonarch()
    {
        var actual = parser.ParseItem(@"Item Class: Helmets
Rarity: Unique
The Dark Monarch
Lich's Circlet
--------
Energy Shield: 195 (augmented)
--------
Requirements:
Level: 84
Int: 224
--------
Sockets: B 
--------
Item Level: 85
--------
{ Unique Modifier — Defences, Energy Shield }
+77(50-100) to maximum Energy Shield
{ Unique Modifier — Minion, Gem }
+1 to Level of all Minion Skill Gems
{ Unique Modifier — Chaos, Resistance }
+34(27-37)% to Chaos Resistance
{ Unique Modifier }
50% reduced Light Radius
{ Unique Modifier }
Maximum number of Summoned Skeletons(...) is Doubled
Cannot have Minions other than Summoned Skeletons(...) — Unscalable Value
--------
""Hate? You speak to me of hate? You have no idea what your persecution inflicts.
How it chokes the heart. Withers the soul. Judge me, and you judge yourself.""
- Saresh, last words, to Sekhema Orbala
");

        Assert.Equal(ItemClass.Helmet, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("The Dark Monarch", actual.TradeItem?.Name);
        Assert.Equal("Lich's Circlet", actual.TradeItem?.Type);

        Assert.False(actual.Properties.Corrupted);
        Assert.Equal(85, actual.Properties.ItemLevel);
        Assert.Equal(195, actual.Properties.EnergyShield);
        Assert.Equal(84, actual.Properties.RequiresLevel);
        Assert.Equal(224, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Blue) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);

        var stat = fixture.AssertHasStat(actual, StatCategory.Explicit, "Maximum number of Summoned Skeletons is Doubled\nCannot have Minions other than Summoned Skeletons");
        Assert.NotNull(stat);
        Assert.Single(stat.Definitions
                          .Where(x => x.TradeIds != null)
                          .SelectMany(x => x.TradeIds!));
        Assert.False(stat.HasValues);
    }

    [Fact]
    public void CorruptionCrown()
    {
        var actual = parser.ParseItem(@"Item Class: Helmets
Rarity: Rare
Corruption Crown
Regicide Mask
--------
Evasion Rating: 234 (augmented)
Energy Shield: 57 (augmented)
--------
Requirements:
Level: 63
Dex: 58
Int: 58
--------
Sockets: G
--------
Item Level: 83
--------
Split Arrow fires 2 additional Projectiles (enchant)
--------
+10 to Dexterity
+83 to Evasion Rating
+26 to maximum Energy Shield
14% increased Rarity of Items found
27% increased Stun and Block Recovery
");

        Assert.Equal(234, actual.Properties.EvasionRating);
        Assert.Equal(57, actual.Properties.EnergyShield);
        Assert.Equal(63, actual.Properties.RequiresLevel);
        Assert.Equal(58, actual.Properties.RequiresDexterity);
        Assert.Equal(58, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.EvasionRating), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Enchant, "Split Arrow fires an additional Projectile", 2);
    }
}
