using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class GloveParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void DeathNails()
    {
        var actual = parser.ParseItem(@"Item Class: Gloves
Rarity: Rare
Death Nails
Assassin's Mitts
--------
Evasion Rating: 104
Energy Shield: 20
--------
Requirements:
Level: 58
Dex: 45
Int: 45
--------
Sockets: G
--------
Item Level: 61
--------
+18 to Intelligence
+73 to maximum Life
+14% to Lightning Resistance
0.23% of Physical Attack Damage Leeched as Mana
");

        Assert.Equal(ItemClass.Gloves, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Assassin's Mitts", actual.TradeItem?.Type);
        Assert.Equal("Death Nails", actual.Name);
        Assert.Equal(104, actual.Properties.EvasionRating);
        Assert.Equal(20, actual.Properties.EnergyShield);
        Assert.Equal(58, actual.Properties.RequiresLevel);
        Assert.Equal(45, actual.Properties.RequiresDexterity);
        Assert.Equal(45, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(61, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to Intelligence", 18);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to maximum Life", 73);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+#% to Lightning Resistance", 14);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% of Physical Attack Damage Leeched as Mana", 0.23);
    }

    [Fact]
    public void AsenathsGentleTouch()
    {
        var actual = parser.ParseItem(@"Item Class: Gloves
Rarity: Unique
Asenath's Gentle Touch
Silk Gloves
--------
Quality: +20% (augmented)
Energy Shield: 28 (augmented)
--------
Requirements:
Level: 25
Int: 39
--------
Sockets: B 
--------
Item Level: 80
--------
Curse Enemies with Despair on Hit (implicit)
Curse Enemies with Enfeeble on Hit (implicit)
--------
+25 to Intelligence
+67 to maximum Life
+72 to maximum Mana
Curse Enemies with Temporal Chains on Hit
Non-Aura Curses you inflict are not removed from Dying Enemies
Enemies near corpses affected by your Curses are Blinded
Enemies Killed near corpses affected by your Curses explode, dealing
3% of their Life as Physical Damage
--------
Cool the head and cool the blade.
--------
Corrupted
");

        Assert.Equal(ItemClass.Gloves, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Silk Gloves", actual.TradeItem?.Type);
        Assert.Equal("Asenath's Gentle Touch", actual.Name);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(28, actual.Properties.EnergyShield);
        Assert.Equal(25, actual.Properties.RequiresLevel);
        Assert.Equal(39, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Blue) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(80, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Corrupted);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);

        var stat = fixture.AssertHasStat(actual, StatCategory.Implicit, "Curse Enemies with Enfeeble on Hit");
        Assert.NotNull(stat);
        Assert.Empty(stat.Values);
    }

    [Fact]
    public void DoryanisFist()
    {
        var actual = parser.ParseItem(@"Item Class: Gloves
Rarity: Unique
Doryani's Fist
Vaal Gauntlets
--------
Armour: 236
Energy Shield: 80 (augmented)
--------
Requirements:
Level: 63
Str: 100 (unmet)
--------
Sockets: W-W-W 
--------
Item Level: 80
--------
{ Unique Modifier — Damage, Elemental, Lightning, Attack }
Adds 190(150-225) to 550(525-600) Lightning Damage to Unarmed Melee Hits
(Unarmed Attacks are any Attacks performed with a hand that is not holding any Item)
{ Unique Modifier — Damage, Elemental, Lightning, Caster }
Adds 99(90-135) to 344(315-360) Lightning Damage to Spells while Unarmed
(You are Unarmed as long as you have no Equipped Weapons)
{ Unique Modifier — Defences, Energy Shield }
+204(200-250) Energy Shield gained on Killing a Shocked Enemy
{ Unique Modifier — Defences, Energy Shield }
+80(80-100) to maximum Energy Shield
{ Unique Modifier — Elemental, Lightning, Ailment }
30% chance to Shock
(Shock increases Damage taken by up to 50%, depending on the amount of Lightning Damage in the hit, for 2 seconds)
{ Unique Modifier }
Grants Level 20 Doryani's Touch Skill
{ Unique Modifier — Elemental, Lightning, Ailment }
30% increased Effect of Lightning Ailments
(Lightning Ailments are Shocked and Sapped)
--------
Doryani's ingenuity raised the Vaal Empire
to unprecedented heights. His curiosity
reduced it to ruins and bones.
");

        Assert.Equal(ItemClass.Gloves, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Vaal Gauntlets", actual.TradeItem?.Type);
        Assert.Equal("Doryani's Fist", actual.Name);
        Assert.Equal(236, actual.Properties.Armour);
        Assert.Equal(80, actual.Properties.EnergyShield);
        Assert.Equal(63, actual.Properties.RequiresLevel);
        Assert.Equal(100, actual.Properties.RequiresStrength);
        Assert.Equal(new[]
        {
            (0, SocketColour.White),
            (0, SocketColour.White),
            (0, SocketColour.White),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(80, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.EnergyShield), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Lightning Damage to Unarmed Melee Hits", 190, 550);
    }

    [Fact]
    public void DragonTalons()
    {
        var actual = parser.ParseItem(@"Item Class: Gloves
Rarity: Rare
Dragon Talons
Vaal Gauntlets
--------
Armour: 234
--------
Requirements:
Level: 68
Str: 100 (unmet)
--------
Sockets: R-W-W 
--------
Item Level: 85
--------
{ Prefix Modifier ""Arcing"" (Tier: 1) — Damage, Elemental, Lightning, Attack }
Adds 2(1-4) to 41(40-43) Lightning Damage to Attacks
{ Suffix Modifier ""of the Elder"" (Tier: 2) — Attack, Gem }
Socketed Gems are Supported by Level 18 Additional Accuracy Support — Unscalable Value
15(11-15)% increased Global Accuracy Rating
{ Suffix Modifier ""of the Maelstrom"" (Tier: 3) — Elemental, Lightning, Resistance }
+38(36-41)% to Lightning Resistance
{ Suffix Modifier ""of the Elder"" (Tier: 1) — Attack, Caster, Speed }
14(13-14)% increased Attack and Cast Speed
--------
Elder Item
");

        Assert.Equal(ItemClass.Gloves, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Vaal Gauntlets", actual.TradeItem?.Type);
        Assert.Equal(234, actual.Properties.Armour);
        Assert.Equal(68, actual.Properties.RequiresLevel);
        Assert.Equal(100, actual.Properties.RequiresStrength);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.White),
            (0, SocketColour.White),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(85, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Socketed Gems are Supported by Level # Additional Accuracy Support", 18);
    }

}
