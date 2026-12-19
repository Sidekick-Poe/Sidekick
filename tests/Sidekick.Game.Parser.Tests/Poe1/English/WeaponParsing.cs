using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class WeaponParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void JadeHatchet()
    {
        var actual = parser.ParseItem(@"Item Class: One Hand Axes
Rarity: Unique
Jade Hatchet
--------
One Handed Axe
Physical Damage: 10-15
Critical Strike Chance: 5.00%
Attacks per Second: 1.45
Weapon Range: 11
--------
Requirements:
Str: 21
--------
Sockets: R-G-B
--------
Item Level: 71
--------
Unidentified
;");

        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Jade Hatchet", actual.TradeItem?.Type);
        Assert.Equal(10, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(15, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.45, actual.Properties.AttacksPerSecond);
        Assert.Equal(21, actual.Properties.RequiresStrength);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.Green),
            (0, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(71, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Unidentified);
    }

    [Fact]
    public void MiracleChant()
    {
        var actual = parser.ParseItem(@"Item Class: Wands
Rarity: Rare
Miracle Chant
Imbued Wand
--------
Wand
Physical Damage: 38-69 (augmented)
Critical Strike Chance: 7.00%
Attacks per Second: 1.50
--------
Requirements:
Level: 59
Int: 188
--------
Sockets: R B
--------
Item Level: 70
--------
33% increased Spell Damage (implicit)
--------
Adds 10 to 16 Physical Damage
24% increased Fire Damage
Attacks with this Weapon Penetrate 10% Lightning Resistance
--------
Crusader Item
");

        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Imbued Wand", actual.TradeItem?.Type);
        Assert.Equal("Miracle Chant", actual.Name);
        Assert.Equal(38, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(69, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(7, actual.Properties.CriticalHitChance);
        Assert.Equal(1.5, actual.Properties.AttacksPerSecond);
        Assert.Equal(59, actual.Properties.RequiresLevel);
        Assert.Equal(188, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Red), (1, SocketColour.Blue) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(70, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Influences.Crusader);

        fixture.AssertHasStat(actual, StatCategory.Implicit, "#% increased Spell Damage", 33);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Physical Damage (Local)", 10, 16);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Fire Damage", 24);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Attacks with this Weapon Penetrate #% Lightning Resistance", 10);
    }

    [Fact]
    public void ShadowAxeoftheBoxer()
    {
        var actual = parser.ParseItem(@"Item Class: One Hand Axes
Rarity: Magic
Shadow Axe of the Boxer
--------
Two Handed Axe
Physical Damage: 42-62
Critical Strike Chance: 5.00%
Attacks per Second: 1.25
Weapon Range: 13
--------
Requirements:
Level: 33
Str: 80
Dex: 37
--------
Sockets: R-R
--------
Item Level: 50
--------
11% reduced Enemy Stun Threshold
");

        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Shadow Axe", actual.TradeItem?.Type);
        Assert.Equal(42, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(62, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.25, actual.Properties.AttacksPerSecond);
        Assert.Equal(33, actual.Properties.RequiresLevel);
        Assert.Equal(80, actual.Properties.RequiresStrength);
        Assert.Equal(37, actual.Properties.RequiresDexterity);
        Assert.Equal(new[] { (0, SocketColour.Red), (0, SocketColour.Red) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(50, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% reduced Enemy Stun Threshold", 11);
    }

    /// <summary>
    /// This unique item can have multiple possible bases.
    /// </summary>
    [Fact]
    public void WingsofEntropy()
    {
        var actual = parser.ParseItem(@"Item Class: Two Hand Axes
Rarity: Unique
Wings of Entropy
Ezomyte Axe
--------
Two Handed Axe
Physical Damage: 144-217 (augmented)
Fire Damage: 81-175 (augmented)
Chaos Damage: 85-177 (augmented)
Critical Strike Chance: 5.70%
Attacks per Second: 1.35
Weapon Range: 13
--------
Requirements:
Level: 62
Str: 140 (unmet)
Dex: 86
--------
Sockets: R-B-R
--------
Item Level: 70
--------
7% Chance to Block Spell Damage
+11% Chance to Block Attack Damage while Dual Wielding
66% increased Physical Damage
Adds 81 to 175 Fire Damage in Main Hand
Adds 85 to 177 Chaos Damage in Off Hand
Counts as Dual Wielding
--------
Fire and Anarchy are the most reliable agents of change.");

        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Wings of Entropy", actual.TradeItem?.Name);
        Assert.Equal("Ezomyte Axe", actual.TradeItem?.Type);
        Assert.Equal(144, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(217, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(81, actual.Properties.FireDamage?.Min);
        Assert.Equal(175, actual.Properties.FireDamage?.Max);
        Assert.Equal(85, actual.Properties.ChaosDamage?.Min);
        Assert.Equal(177, actual.Properties.ChaosDamage?.Max);
        Assert.Equal(5.7, actual.Properties.CriticalHitChance);
        Assert.Equal(1.35, actual.Properties.AttacksPerSecond);
        Assert.Equal(62, actual.Properties.RequiresLevel);
        Assert.Equal(140, actual.Properties.RequiresStrength);
        Assert.Equal(86, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.Blue),
            (0, SocketColour.Red),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(70, actual.Properties.ItemLevel);

        Assert.Equal(243.7, actual.Properties.PhysicalDps);
        Assert.Equal(172.80, actual.Properties.ElementalDps);
        Assert.Equal(176.9, actual.Properties.ChaosDps);
        Assert.Equal(593.4, actual.Properties.TotalDps);
    }

    [Fact]
    public void DaressosPassion()
    {
        var actual = parser.ParseItem(@"Item Class: Thrusting One Hand Swords
Rarity: Unique
Daresso's Passion
Estoc
--------
One Handed Sword
Physical Damage: 58-90 (augmented)
Elemental Damage: 36-43 (cold)
Critical Strike Chance: 5.50%
Attacks per Second: 1.50
Weapon Range: 1.4 metres
--------
Requirements:
Level: 43
Dex: 140 (unmet)
--------
Sockets: B-G 
--------
Item Level: 84
--------
+25% to Global Critical Strike Multiplier (implicit)
--------
Adds 37 to 40 Physical Damage
Adds 36 to 43 Cold Damage
20% reduced Frenzy Charge Duration
25% chance to gain a Frenzy Charge on Kill
76% increased Damage while you have no Frenzy Charges
--------
It doesn't matter how well the young swordsman trains.
All form and finesse are forgotten when blood first hits the ground.
");

        Assert.Equal(ItemClass.OneHandSword, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Daresso's Passion", actual.TradeItem?.Name);
        Assert.Equal("Estoc", actual.TradeItem?.Type);
        Assert.Equal(5.5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.5, actual.Properties.AttacksPerSecond);
        Assert.Equal(43, actual.Properties.RequiresLevel);
        Assert.Equal(140, actual.Properties.RequiresDexterity);
        Assert.Equal(new[] { (0, SocketColour.Blue), (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(84, actual.Properties.ItemLevel);

        // Verify physical damage
        Assert.Equal(58, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(90, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(111, actual.Properties.PhysicalDps);

        // Verify elemental damages
        Assert.Equal(36, actual.Properties.ColdDamage?.Min);
        Assert.Equal(43, actual.Properties.ColdDamage?.Max);

        AssertExtensions.AssertCloseEnough(59.2, actual.Properties.ElementalDps);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Frenzy Charge Duration", -20);
    }

    [Fact]
    public void Reefbane()
    {
        var actual = parser.ParseItem(@"Item Class: Fishing Rods
Rarity: Unique
Reefbane
Fishing Rod
--------
Fishing Rod
Physical Damage: 8-15
Critical Strike Chance: 5.00%
Attacks per Second: 1.20
Weapon Range: 13
--------
Sockets: G-R R R
--------
Item Level: 85
--------
31% increased Cast Speed
Thaumaturgical Lure
10% increased Quantity of Fish Caught
Glows while in an Area containing a Unique Fish
--------
He cast far into the ocean
And tore out her heart.
--------
Note: ~price 40 chaos
");

        Assert.Equal(ItemClass.FishingRod, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Reefbane", actual.TradeItem?.Name);
        Assert.Equal("Fishing Rod", actual.TradeItem?.Type);
        Assert.Equal(8, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(15, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(new[]
        {
            (0, SocketColour.Green),
            (0, SocketColour.Red),
            (1, SocketColour.Red),
            (2, SocketColour.Red),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(85, actual.Properties.ItemLevel);
    }

    [Fact]
    public void OrnateMace()
    {
        var actual = parser.ParseItem(@"Item Class: One Hand Maces
Rarity: Rare
Ornate Mace
--------
One Handed Mace
Physical Damage: 53-67
Critical Strike Chance: 5.00%
Attacks per Second: 1.20
Weapon Range: 11
--------
Requirements:
Strength: 161
--------
Sockets: R-R-R
--------
Item Level: 76
--------
15% reduced Enemy Stun Threshold (implicit)
--------
Unidentified
--------
Hunter Item");

        Assert.Equal(ItemClass.OneHandMace, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Ornate Mace", actual.TradeItem?.Type);
        Assert.Equal(53, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(67, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.Red),
            (0, SocketColour.Red),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(76, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Unidentified);
        Assert.True(actual.Properties.Influences.Hunter);
    }

    [Fact]
    public void CarrionStinger()
    {
        var actual = parser.ParseItem(@"Item Class: Thrusting One Hand Swords
Rarity: Rare
Carrion Stinger
Apex Rapier
--------
One Handed Sword
Quality: +20% (augmented)
Physical Damage: 107-236 (augmented)
Elemental Damage: 37-74 (augmented)
Critical Strike Chance: 5.70%
Attacks per Second: 1.40
Weapon Range: 1.4 metres
--------
Requirements:
Level: 60
Dex: 176
--------
Sockets: B-G-B 
--------
Item Level: 75
--------
+35% to Global Critical Strike Multiplier (implicit)
--------
129% increased Physical Damage
Adds 10 to 19 Physical Damage
Adds 37 to 74 Fire Damage
+20% to Lightning Resistance
25% increased Stun Duration on Enemies
22% chance to Impale Enemies on Hit with Attacks
Trigger a Socketed Spell when you Use a Skill, with a 8 second Cooldown (crafted)
Spells Triggered this way have 150% more Cost (crafted)
");

        Assert.Equal(ItemClass.OneHandSword, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Apex Rapier", actual.TradeItem?.Type);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(107, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(236, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(37, actual.Properties.FireDamage?.Min);
        Assert.Equal(74, actual.Properties.FireDamage?.Max);
        Assert.Equal(5.7, actual.Properties.CriticalHitChance);
        Assert.Equal(1.4, actual.Properties.AttacksPerSecond);
        Assert.Equal(60, actual.Properties.RequiresLevel);
        Assert.Equal(176, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Green),
            (0, SocketColour.Blue),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(75, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Crafted, "#% chance to Trigger a Socketed Spell on Using a Skill, with a 8 second Cooldown\nSpells Triggered this way have 150% more Cost");
    }

    [Fact]
    public void PhoenixBane()
    {
        var actual = parser.ParseItem(@"Item Class: Thrusting One Hand Swords
Rarity: Rare
Phoenix Bane
Fancy Foil
--------
One Handed Sword
Physical Damage: 37-71 (augmented)
Elemental Damage: 56-105 (augmented), 10-175 (augmented)
Critical Strike Chance: 7.04% (augmented)
Attacks per Second: 1.71 (augmented)
Weapon Range: 1.4 metres
--------
Requirements:
Level: 58
Dex: 167
--------
Sockets: G-G G 
--------
Item Level: 57
--------
+25% to Global Critical Strike Multiplier (implicit)
--------
Adds 9 to 20 Physical Damage
Adds 56 to 105 Fire Damage
Adds 10 to 175 Lightning Damage
7% increased Attack Speed
28% increased Critical Strike Chance
9% increased Lightning Damage (crafted)");

        Assert.Equal(ItemClass.OneHandSword, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Fancy Foil", actual.TradeItem?.Type);
        Assert.Equal(37, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(71, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(56, actual.Properties.FireDamage?.Min);
        Assert.Equal(105, actual.Properties.FireDamage?.Max);
        Assert.Equal(10, actual.Properties.LightningDamage?.Min);
        Assert.Equal(175, actual.Properties.LightningDamage?.Max);
        Assert.Equal(7.04, actual.Properties.CriticalHitChance);
        Assert.Equal(1.71, actual.Properties.AttacksPerSecond);
        Assert.Equal(58, actual.Properties.RequiresLevel);
        Assert.Equal(167, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Green),
            (0, SocketColour.Green),
            (1, SocketColour.Green),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(57, actual.Properties.ItemLevel);

        Assert.Equal(110.30, actual.Properties.PhysicalDpsWithQuality);
        Assert.Equal(295.90, actual.Properties.ElementalDps);

        fixture.AssertHasStat(actual, StatCategory.Crafted, "#% increased Lightning Damage", 9);
    }

    [Fact]
    public void ArmageddonSpire()
    {
        var actual = parser.ParseItem(@"Item Class: Staves
Rarity: Rare
Armageddon Spire
Imperial Staff
--------
Staff
Physical Damage: 57-171
Critical Strike Chance: 8.50%
Attacks per Second: 1.15
Weapon Range: 1.3 metres
--------
Requirements:
Level: 66
Str: 113
Int: 113
--------
Sockets: G 
--------
Item Level: 83
--------
+25% Chance to Block Spell Damage while wielding a Staff (implicit)
--------
+44% to Damage over Time Multiplier (fractured)
+35% to Chaos Damage over Time Multiplier
25% increased Fire Damage
Adds 25 to 48 Cold Damage to Spells
--------
Fractured Item
--------
Note: ~price 30 chaos
");

        Assert.Equal(ItemClass.Staff, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Imperial Staff", actual.TradeItem?.Type);
        Assert.Equal(57, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(171, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(8.5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.15, actual.Properties.AttacksPerSecond);
        Assert.Equal(66, actual.Properties.RequiresLevel);
        Assert.Equal(113, actual.Properties.RequiresStrength);
        Assert.Equal(113, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[] { (0, SocketColour.Green) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Fractured);

        fixture.AssertHasStat(actual, StatCategory.Fractured, "+#% to Damage over Time Multiplier", 44);
    }

    [Fact]
    public void RelentlessFury()
    {
        var actual = parser.ParseItem(@"Item Class: One Hand Axes
Rarity: Unique
Relentless Fury
Decorative Axe
--------
One Handed Axe
Physical Damage: 62-113 (augmented)
Critical Strike Chance: 5.00%
Attacks per Second: 1.20
Weapon Range: 1.1 metres
--------
Requirements:
Level: 29
Str: 80
Dex: 23
--------
Sockets: R G R 
--------
Item Level: 83
--------
Adds 4 to 6 Physical Damage (implicit)
Melee Hits have 12% chance to Fortify (implicit)
--------
71% increased Physical Damage
Adds 5 to 10 Physical Damage
2% of Physical Attack Damage Leeched as Life
Culling Strike
You gain Onslaught for 3 seconds on Culling Strike
100% chance to Avoid being Chilled during Onslaught
--------
Relentless fury
Sunder my every foe
Fuel my boiling blood
--------
Corrupted");

        Assert.Equal(ItemClass.OneHandAxe, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Decorative Axe", actual.TradeItem?.Type);
        Assert.Equal(62, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(113, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(29, actual.Properties.RequiresLevel);
        Assert.Equal(80, actual.Properties.RequiresStrength);
        Assert.Equal(23, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (1, SocketColour.Green),
            (2, SocketColour.Red),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Corrupted);

        fixture.AssertHasStat(actual, StatCategory.Implicit, "Melee Hits Fortify", 12);
    }

    [Fact]
    public void DamnationCall()
    {
        var actual = parser.ParseItem(@"Item Class: Wands
Rarity: Rare
Damnation Call
Prophecy Wand
--------
Wand
Quality: +20% (augmented)
Physical Damage: 31-58 (augmented)
Critical Strike Chance: 8.70%
Attacks per Second: 1.50
--------
Requirements:
Level: 68
Int: 245
--------
Sockets: B-B G 
--------
Item Level: 85
--------
39% increased Spell Damage (implicit)
--------
1% increased Spell Damage per 16 Intelligence
Adds 1 to 5 Lightning Damage to Attacks with this Weapon per 10 Intelligence
Adds 43 to 86 Cold Damage to Spells
29% increased Lightning Damage
10% increased Attack Speed while a Rare or Unique Enemy is Nearby (crafted)
--------
Shaper Item
Elder Item");

        Assert.Equal(ItemClass.Wand, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Prophecy Wand", actual.TradeItem?.Type);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(31, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(58, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(8.7, actual.Properties.CriticalHitChance);
        Assert.Equal(1.5, actual.Properties.AttacksPerSecond);
        Assert.Equal(68, actual.Properties.RequiresLevel);
        Assert.Equal(245, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.Blue),
            (0, SocketColour.Blue),
            (1, SocketColour.Green),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(85, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Lightning Damage to Attacks with this Weapon per 10 Intelligence", 1, 5);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Spell Damage per 16 Intelligence", 1);
    }

    [Fact]
    public void BroodButcher()
    {
        var actual = parser.ParseItem(@"Item Class: Two Hand Axes
Rarity: Rare
Brood Butcher
Despot Axe
--------
Two Handed Axe
Physical Damage: 113-170 (augmented)
Elemental Damage: 14-229 (augmented)
Critical Strike Chance: 5.00%
Attacks per Second: 1.40
Weapon Range: 1.3 metres
--------
Requirements:
Level: 66
Str: 140
Dex: 86
--------
Sockets: R 
--------
Item Level: 85
--------
+36% to Damage over Time Multiplier (fractured)
+47 to Dexterity
Adds 23 to 48 Physical Damage
Adds 14 to 229 Lightning Damage
15% increased Stun Duration on Enemies
--------
Fractured Item
");

        Assert.Equal(ItemClass.TwoHandAxe, actual.ItemClass.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Despot Axe", actual.TradeItem?.Type);
        Assert.Equal(113, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(170, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(14, actual.Properties.LightningDamage?.Min);
        Assert.Equal(229, actual.Properties.LightningDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.4, actual.Properties.AttacksPerSecond);
        Assert.Equal(66, actual.Properties.RequiresLevel);
        Assert.Equal(140, actual.Properties.RequiresStrength);
        Assert.Equal(86, actual.Properties.RequiresDexterity);
        Assert.Equal(new[] { (0, SocketColour.Red) }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(85, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        Assert.Equal(14, actual.Properties.LightningDamage?.Min);
        Assert.Equal(229, actual.Properties.LightningDamage?.Max);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Physical Damage", 23, 48);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Lightning Damage", 14, 229);

        fixture.AssertDoesNotHaveStat(actual, StatCategory.Pseudo, "Adds # to # Elemental Damage");
    }

    [Fact]
    public void TheConsumingDark()
    {
        var actual = parser.ParseItem(@"Item Class: Rune Daggers
Rarity: Unique
The Consuming Dark
Fiend Dagger
--------
Rune Dagger
Physical Damage: 22-87
Critical Strike Chance: 9.00%
Attacks per Second: 1.20
Weapon Range: 1 metre
--------
Requirements:
Level: 53
Dex: 58
Int: 123
--------
Sockets: W W-W 
--------
Item Level: 83
--------
{ Implicit Modifier — Critical }
55(50-55)% increased Global Critical Strike Chance
--------
{ Unique Modifier — Damage, Elemental, Fire, Chaos }
30% of Fire Damage Converted to Chaos Damage
{ Unique Modifier — Elemental, Fire, Caster, Gem }
+1 to Level of all Fire Spell Skill Gems
{ Unique Modifier — Damage, Elemental, Fire }
50(40-60)% increased Fire Damage
{ Unique Modifier — Attribute }
+22(20-40) to Intelligence
{ Unique Modifier — Chaos, Ailment }
Your Chaos Damage has 60% chance to Poison Enemies
(Poison deals Chaos Damage over time, based on the base Physical and Chaos Damage of the Skill. Multiple instances of Poison stack)
--------
The brightest flames cast the darkest shadows.
");

        Assert.Equal(ItemClass.Dagger, actual.ItemClass.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("The Consuming Dark", actual.TradeItem?.Name);
        Assert.Equal("Fiend Dagger", actual.TradeItem?.Type);
        Assert.Equal(22, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(87, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(9, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(53, actual.Properties.RequiresLevel);
        Assert.Equal(58, actual.Properties.RequiresDexterity);
        Assert.Equal(123, actual.Properties.RequiresIntelligence);
        Assert.Equal(new[]
        {
            (0, SocketColour.White),
            (1, SocketColour.White),
            (1, SocketColour.White),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(83, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Implicit, "#% increased Global Critical Strike Chance", 55);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% of Fire Damage Converted to Chaos Damage", 30);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to Level of all Fire Spell Skill Gems", 1);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Fire Damage", 50);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "+# to Intelligence", 22);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Your Chaos Damage has #% chance to Poison Enemies", 60);
    }

    [Fact]
    public void FrostedVaalAxeofRecuperation()
    {
        var actual = parser.ParseItem(@"Item Class: Two Hand Axes
Rarity: Magic
Frosted Vaal Axe of Recuperation
--------
Two Handed Axe
Physical Damage: 104-174
Elemental Damage: 3-7 (augmented)
Critical Strike Chance: 5.00%
Attacks per Second: 1.15
Weapon Range: 1.3 metres
--------
Requirements:
Level: 64
Str: 158 (unmet)
Dex: 76
--------
Sockets: R-W W W-W-W 
--------
Item Level: 71
--------
{ Implicit Modifier — Attack }
25% chance to Maim on Hit
(Maimed enemies have 30% reduced Movement Speed)
--------
{ Prefix Modifier ""Frosted"" (Tier: 10) — Damage, Elemental, Cold, Attack }
Adds 3(2-3) to 7(6-7) Cold Damage
{ Suffix Modifier ""of Recuperation"" (Tier: 2) — Life, Attack }
Grants 24(23-26) Life per Enemy Hit
");

        Assert.Equal(ItemClass.TwoHandAxe, actual.ItemClass.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal("Vaal Axe", actual.TradeItem?.Type);
        Assert.Equal(104, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(174, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(3, actual.Properties.ColdDamage?.Min);
        Assert.Equal(7, actual.Properties.ColdDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.15, actual.Properties.AttacksPerSecond);
        Assert.Equal(64, actual.Properties.RequiresLevel);
        Assert.Equal(158, actual.Properties.RequiresStrength);
        Assert.Equal(76, actual.Properties.RequiresDexterity);
        Assert.Equal(new[]
        {
            (0, SocketColour.Red),
            (0, SocketColour.White),
            (1, SocketColour.White),
            (2, SocketColour.White),
            (2, SocketColour.White),
            (2, SocketColour.White),
        }, actual.Properties.Sockets!.Select(x => (x.Group, x.Colour)));
        Assert.Equal(71, actual.Properties.ItemLevel);
    }
}
