using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Filters.Types;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe2.Parser;

[Collection(Collections.Poe2EnglishFixture)]
public class WeaponParsing(Poe2EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void ChalybeousAshenStaffoftheAugur()
    {
        var actual = parser.ParseItem(
        @"Item Class: Staves
Rarity: Magic
Chalybeous Ashen Staff of the Augur
--------
Requirements:
Level: 58
Int: 133 (unmet)
--------
Item Level: 60
--------
+148 to maximum Mana
+20 to Intelligence
");

        Assert.Equal(ItemClass.Staff, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Ashen Staff", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(60, actual.Properties.ItemLevel);
        Assert.Equal(58, actual.Properties.RequiresLevel);
        Assert.Equal(133, actual.Properties.RequiresIntelligence);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "# to maximum Mana", 148);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "# to Intelligence", 20);
    }

    [Fact]
    public void BroodFletch()
    {
        var actual = parser.ParseItem(
        @"Item Class: Bows
Rarity: Rare
Brood Fletch
Expert Composite Bow
--------
Quality: +14% (augmented)
Physical Damage: 177-289 (augmented)
Cold Damage: 39-75 (augmented)
Critical Hit Chance: 5.00%
Attacks per Second: 1.20
--------
Requirements:
Level: 72
Dex: 125 (augmented)
--------
Sockets: S S
--------
Item Level: 76
--------
40% increased Physical Damage (rune)
--------
73% increased Physical Damage
Adds 24 to 37 Physical Damage
Adds 39 to 75 Cold Damage
35% reduced Attribute Requirements
+3 to Level of all Projectile Skills
Leeches 4.02% of Physical Damage as Mana
");

        Assert.Equal(ItemClass.Bow, actual.ItemClass?.Type);
        Assert.Equal("Composite Bow", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(76, actual.Properties.ItemLevel);
        Assert.Equal(14, actual.Properties.Quality);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(72, actual.Properties.RequiresLevel);
        Assert.Equal(125, actual.Properties.RequiresDexterity);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.ColdDamage), actual.Properties.AugmentedProperties);

        // Verify physical damage
        Assert.Equal(177, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(289, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(279.6, actual.Properties.PhysicalDps);

        // Verify elemental damages
        Assert.Equal(39, actual.Properties.ColdDamage?.Min);
        Assert.Equal(75, actual.Properties.ColdDamage?.Max);
        Assert.Equal(68.4, actual.Properties.ElementalDps);

        fixture.AssertHasStat(actual, StatCategory.Rune, "#% increased Physical Damage", 40);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Physical Damage", 73);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Physical Damage", 24, 37);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Cold Damage", 39, 75);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Attribute Requirements", -35);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "# to Level of all Projectile Skills", 3);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Leeches #% of Physical Damage as Mana", 4.02);
    }

    [Fact]
    public void BloodCore()
    {
        var actual = parser.ParseItem(@"Item Class: Crossbows
Rarity: Rare
Blood Core
Bleak Crossbow
--------
Physical Damage: 23-92
Elemental Damage: 20-31 (fire), 2-91 (lightning)
Critical Hit Chance: 5.00%
Attacks per Second: 1.60
Reload Time: 0.80
--------
Requirements:
Level: 62
Str: 78
Dex: 78
--------
Item Level: 69
--------
Adds 20 to 31 Fire Damage
Adds 2 to 91 Lightning Damage
Grants 3 Life per Enemy Hit
");

        Assert.Equal(ItemClass.Crossbow, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Bleak Crossbow", actual.TradeItem?.Type);
        Assert.Equal("Blood Core", actual.Name);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.6, actual.Properties.AttacksPerSecond);
        Assert.Equal(62, actual.Properties.RequiresLevel);
        Assert.Equal(78, actual.Properties.RequiresStrength);
        Assert.Equal(78, actual.Properties.RequiresDexterity);
        Assert.Equal(69, actual.Properties.ItemLevel);

        // Verify physical damage
        Assert.Equal(23, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(92, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(92.0, actual.Properties.PhysicalDps);

        // Verify elemental damages
        Assert.Equal(20, actual.Properties.FireDamage?.Min);
        Assert.Equal(31, actual.Properties.FireDamage?.Max);

        Assert.Equal(2, actual.Properties.LightningDamage?.Min);
        Assert.Equal(91, actual.Properties.LightningDamage?.Max);

        // Verify DPS calculations
        Assert.Equal(115.2, actual.Properties.ElementalDps);// ((20+31)/2 + (2+91)/2) * 1.60
        AssertExtensions.AssertCloseEnough(207.2, actual.Properties.TotalDps);// 92.0 + 115.2
    }

    [Fact]
    public void AdvancedCultistBowoftheParched()
    {
        var actual = parser.ParseItem(@"Item Class: Unknown
Rarity: Magic
Advanced Cultist Bow of the Parched
--------
Bow
Chaos Damage: 41-69
Critical Hit Chance: 5.00%
Attacks per Second: 1.20
Weapon Range: 11
--------
Requirements:
Level: 59
Dex: 135
--------
Item Level: 60
--------
Leeches 5.82% of Physical Damage as Mana");

        Assert.Equal(ItemClass.Bow, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Cultist Bow", actual.TradeItem?.Type);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.2, actual.Properties.AttacksPerSecond);
        Assert.Equal(59, actual.Properties.RequiresLevel);
        Assert.Equal(135, actual.Properties.RequiresDexterity);
        Assert.Equal(60, actual.Properties.ItemLevel);

        // Verify the chaos damage range is parsed correctly
        Assert.Equal(41, actual.Properties.ChaosDamage?.Min);
        Assert.Equal(69, actual.Properties.ChaosDamage?.Max);

        // Verify DPS calculations
        Assert.Equal(66.0, actual.Properties.ChaosDps);
        Assert.Equal(66.0, actual.Properties.TotalDps);
    }

    [Fact]
    public void BurningRattlingSceptre()
    {
        var actual = parser.ParseItem(@"Item Class: Sceptres
Rarity: Magic
Burning Rattling Sceptre
--------
Spirit: 100
--------
Requires: Level 66, 46 Str, 117 Int
--------
Item Level: 70
--------
Allies in your Presence deal 9 to 13 additional Attack Fire Damage
");

        Assert.Equal(ItemClass.Sceptre, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Rattling Sceptre", actual.TradeItem?.Type);
        Assert.Equal(66, actual.Properties.RequiresLevel);
        Assert.Equal(46, actual.Properties.RequiresStrength);
        Assert.Equal(117, actual.Properties.RequiresIntelligence);

        Assert.Equal(100, actual.Properties.Spirit);
        Assert.Equal(70, actual.Properties.ItemLevel);
    }

    [Fact]
    public void PreciseIronheadSpear()
    {
        var actual = parser.ParseItem(@"Item Class: Spears
Rarity: Magic
Precise Ironhead Spear
--------
Physical Damage: 7-13
Critical Hit Chance: 5.00%
Attacks per Second: 1.60
--------
Requires: Level 5, 11 Dex
--------
Item Level: 5
--------
Grants Skill: Spear Throw
--------
+32 to Accuracy Rating

");

        Assert.Equal(ItemClass.Spear, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Ironhead Spear", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(7, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(13, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.6, actual.Properties.AttacksPerSecond);
        Assert.Equal(5, actual.Properties.RequiresLevel);
        Assert.Equal(11, actual.Properties.RequiresDexterity);
        Assert.Equal(5, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "# to Accuracy Rating", 32);
    }

    [Fact]
    public void HypnoticEdge()
    {
        var actual = parser.ParseItem(@"Item Class: Spears
Rarity: Rare
Hypnotic Edge
Forked Spear
--------
Quality: +11% (augmented)
Physical Damage: 31-52 (augmented)
Elemental Damage: 2-4 (cold), 3-67 (lightning)
Critical Hit Chance: 6.40% (augmented)
Attacks per Second: 1.84 (augmented)
--------
Requires: Level 26, 20 Str, 48 Dex
--------
Sockets: S 
--------
Item Level: 32
--------
Adds 1 to 20 Lightning Damage (rune)
--------
Grants Skill: Spear Throw
--------
Adds 11 to 15 Physical Damage
Adds 2 to 4 Cold Damage
Adds 2 to 47 Lightning Damage
+1.4% to Critical Hit Chance
15% increased Attack Speed
Grants 3 Life per Enemy Hit
");

        Assert.Equal(ItemClass.Spear, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Forked Spear", actual.TradeItem?.Type);
        Assert.Equal("Hypnotic Edge", actual.Name);
        Assert.Equal(11, actual.Properties.Quality);
        Assert.Equal(6.4, actual.Properties.CriticalHitChance);
        Assert.Equal(1.84, actual.Properties.AttacksPerSecond);
        Assert.Equal(26, actual.Properties.RequiresLevel);
        Assert.Equal(20, actual.Properties.RequiresStrength);
        Assert.Equal(48, actual.Properties.RequiresDexterity);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2));
        Assert.Equal(32, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.CriticalHitChance), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.AttacksPerSecond), actual.Properties.AugmentedProperties);

        // Verify physical damage
        Assert.Equal(31, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(52, actual.Properties.PhysicalDamage?.Max);
        AssertExtensions.AssertCloseEnough(76.4, actual.Properties.PhysicalDps);

        // Verify elemental damages
        Assert.Equal(2, actual.Properties.ColdDamage?.Min);
        Assert.Equal(4, actual.Properties.ColdDamage?.Max);

        Assert.Equal(3, actual.Properties.LightningDamage?.Min);
        Assert.Equal(67, actual.Properties.LightningDamage?.Max);

        // Verify DPS calculations
        AssertExtensions.AssertCloseEnough(69.9, actual.Properties.ElementalDps);
        AssertExtensions.AssertCloseEnough(146.3, actual.Properties.TotalDps);
    }

    [Fact]
    public async Task KrakenPillar()
    {
        var actual = parser.ParseItem(@"Item Class: Quarterstaves
Rarity: Rare
Kraken Pillar
Slicing Quarterstaff
--------
Quality: +20% (augmented)
Physical Damage: 45-94 (augmented)
Elemental Damage: 14-21 (fire), 14-27 (cold), 1-46 (lightning)
Critical Hit Chance: 10.00%
Attacks per Second: 1.65 (augmented)
--------
        Requires: Level 33, 60 Dex, 25 Int
        --------
Sockets: S S 
        --------
        Item Level: 35
--------
7% increased Attack Speed (enchant)
--------
30% increased Physical Damage (rune)
--------
Adds 14 to 21 Fire Damage
Adds 14 to 27 Cold Damage
Adds 1 to 46 Lightning Damage
11% increased Attack Speed
+3 to Level of all Melee Skills
Leeches 5.21% of Physical Damage as Life
--------
Corrupted
");

        Assert.Equal(ItemClass.Warstaff, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Slicing Quarterstaff", actual.TradeItem?.Type);
        Assert.Equal("Kraken Pillar", actual.Name);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(10, actual.Properties.CriticalHitChance);
        Assert.Equal(1.65, actual.Properties.AttacksPerSecond);
        Assert.Equal(33, actual.Properties.RequiresLevel);
        Assert.Equal(60, actual.Properties.RequiresDexterity);
        Assert.Equal(25, actual.Properties.RequiresIntelligence);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Equal(35, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Corrupted);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.AttacksPerSecond), actual.Properties.AugmentedProperties);

        // Verify physical damage
        Assert.Equal(45, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(94, actual.Properties.PhysicalDamage?.Max);
        AssertExtensions.AssertCloseEnough(114.7, actual.Properties.PhysicalDps);

        // Verify elemental damages
        Assert.Equal(14, actual.Properties.FireDamage?.Min);
        Assert.Equal(21, actual.Properties.FireDamage?.Max);

        Assert.Equal(14, actual.Properties.ColdDamage?.Min);
        Assert.Equal(27, actual.Properties.ColdDamage?.Max);

        Assert.Equal(1, actual.Properties.LightningDamage?.Min);
        Assert.Equal(46, actual.Properties.LightningDamage?.Max);

        // Verify DPS calculations
        AssertExtensions.AssertCloseEnough(101.5, actual.Properties.ElementalDps);
        AssertExtensions.AssertCloseEnough(216.2, actual.Properties.TotalDps);

        var statFilters = await fixture.StatParser.GetFilters(actual);
        var meleeStat = statFilters.Flatten().OfType<StatFilter>().FirstOrDefault(s => s.Text == "+3 to Level of all Melee Skills");
        Assert.NotNull(meleeStat);
        Assert.Equal(3, meleeStat.Min);
    }

    [Fact]
    public async Task DragonCore()
    {
        var actual = parser.ParseItem(@"Item Class: Crossbows
Rarity: Rare
Dragon Core
Siege Crossbow
--------
Quality: +29% (augmented)
Physical Damage: 414-1,043 (augmented)
Critical Hit Chance: 5.00%
Attacks per Second: 2.07 (augmented)
Reload Time: 0.60 (augmented)
--------
Requires: Level 79, 89 (unmet) Str, 89 Dex
--------
Sockets: S S 
--------
Item Level: 82
--------
36% increased Physical Damage (rune)
--------
Grenade Skills Fire an additional Projectile (implicit)
--------
25% increased Attack Speed (fractured)
251% increased Physical Damage
+175 to Accuracy Rating
+7 to Level of all Projectile Skills
Loads 2 additional bolts
Adds 54 to 94 Physical Damage (desecrated)
--------
Fractured Item
--------
Note: ~price 1 mirror");

        Assert.Equal(ItemClass.Crossbow, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Siege Crossbow", actual.TradeItem?.Type);
        Assert.Equal("Dragon Core", actual.Name);
        Assert.True(actual.Properties.Fractured);
        Assert.Equal(29, actual.Properties.Quality);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(2.07, actual.Properties.AttacksPerSecond);
        Assert.Equal(79, actual.Properties.RequiresLevel);
        Assert.Equal(89, actual.Properties.RequiresStrength);
        Assert.Equal(89, actual.Properties.RequiresDexterity);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.AttacksPerSecond), actual.Properties.AugmentedProperties);

        // Verify physical damage
        Assert.Equal(414, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(1043, actual.Properties.PhysicalDamage?.Max);

        fixture.AssertHasStat(actual, StatCategory.Rune, "#% increased Physical Damage", 36);
        fixture.AssertHasStat(actual, StatCategory.Fractured, "#% increased Attack Speed", 25);
        fixture.AssertHasStat(actual, StatCategory.Desecrated, "Adds # to # Physical Damage", 54, 94);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Loads an additional bolt", 2);
        fixture.AssertDoesNotHaveStat(actual, StatCategory.Fractured, "Loads an additional bolt");

        var modifierFilters = await fixture.StatParser.GetFilters(actual);

        var fracturedFilter = modifierFilters
            .OfType<StatFilter>()
            .FirstOrDefault(x => x.Stat.Category == StatCategory.Fractured);
        fracturedFilter ??= modifierFilters.OfType<ExpandableFilter>()
            .SelectMany(x => x.Filters)
            .OfType<StatFilter>()
            .FirstOrDefault(x => x.Stat.Category == StatCategory.Fractured);

        Assert.NotNull(fracturedFilter);
        Assert.True(fracturedFilter.UsePrimaryCategory);
        Assert.Equal(StatCategory.Fractured, fracturedFilter.Stat.Category);

        var desecratedFilter = modifierFilters
            .OfType<StatFilter>()
            .FirstOrDefault(x => x.Stat.Category == StatCategory.Desecrated);
        desecratedFilter ??= modifierFilters.OfType<ExpandableFilter>()
            .SelectMany(x => x.Filters)
            .OfType<StatFilter>()
            .FirstOrDefault(x => x.Stat.Category == StatCategory.Desecrated);

        Assert.NotNull(desecratedFilter);
        Assert.False(desecratedFilter.UsePrimaryCategory);
        Assert.Equal(StatCategory.Desecrated, desecratedFilter.Stat.Category);
    }

    [Fact]
    public void Gatecrasher()
    {
        var actual = parser.ParseItem(
        @"Item Class: Crossbows
Rarity: Unique
Gatecrasher
Sturdy Crossbow
--------
Physical Damage: 12-72 (augmented)
Lightning Damage: 1-30 (lightning)
Critical Hit Chance: 5.00%
Attacks per Second: 1.45
Reload Time: 0.68 (augmented)
--------
        Requires: Level 30, 13 Str, 13 Dex
        --------
Sockets: S S
        --------
        Item Level: 72
--------
Adds 1 to 30 Lightning Damage (rune)
Gain 30 Mana per enemy killed (rune)
--------
Grants Skill: Level 16 Kinetic Overload
--------
{ Unique Modifier — Damage, Physical, Attack }
Adds 1 to 47(41-52) Physical Damage
{ Unique Modifier — Attack, Speed }
11(7-14)% increased Reload speed
{ Unique Modifier — Attack }
Loads an additional bolt
{ Unique Modifier }
+25% to Block chance
{ Unique Modifier — Elemental, Lightning, Ailment }
Physical Damage from Hits also Contributes to Shock Chance — Unscalable Value
--------
""Diplomacy is a civilised art,"" Gaius shouted. His Eternal legion
readied their weapons, aiming at the gate. Ezomytes gathered
above it, eyes wide. ""But to savages, we show no mercy!""");

        Assert.Equal(ItemClass.Crossbow, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Gatecrasher", actual.TradeItem?.Name);
        Assert.Equal("Sturdy Crossbow", actual.TradeItem?.Type);
        Assert.Equal(72, actual.Properties.ItemLevel);
        Assert.Equal(30, actual.Properties.RequiresLevel);
        Assert.Equal(13, actual.Properties.RequiresStrength);
        Assert.Equal(13, actual.Properties.RequiresDexterity);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.45, actual.Properties.AttacksPerSecond);
        Assert.Equal(12, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(72, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(1, actual.Properties.LightningDamage?.Min);
        Assert.Equal(30, actual.Properties.LightningDamage?.Max);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Rune, "Adds # to # Lightning Damage", 1, 30);
        fixture.AssertHasStat(actual, StatCategory.Rune, "Gain # Mana per enemy killed", 30);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Physical Damage", 1, 47);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Reload speed", 11);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Loads an additional bolt");
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% to Block chance", 25);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Physical Damage from Hits also Contributes to Shock Chance");
    }

    [Fact]
    public void GloomCore()
    {
        var actual = parser.ParseItem(
        @"Item Class: Crossbows
Rarity: Rare
Gloom Core
Elegant Crossbow
--------
Quality: +20% (augmented)
Physical Damage: 37-148 (augmented)
Fire Damage: 373-601 (fire)
Critical Hit Chance: 5.00%
Attacks per Second: 1.65
Reload Time: 0.85
--------
Requires: Level 78, 89 Str, 89 Dex
--------
Sockets: S S
--------
Item Level: 81
--------
Forged by the Passion of Aldur (rune)
40% increased Ignite Magnitude (rune)
--------
{ Implicit Modifier }
35(20-30)% chance to Pierce an Enemy
--------
{ Prefix Modifier ""Carbonising"" (Tier: 1) — Damage, Elemental, Fire, Attack }
Adds 174(135-156) to 260(205-236) Fire Damage
{ Prefix Modifier ""Carbonising"" (Tier: 1) — Damage, Elemental, Fire, Attack }
Adds 151(135-156) to 250(205-236) Fire Damage
{ Prefix Modifier ""Incinerating"" (Tier: 4) — Damage, Elemental, Fire, Attack }
Adds 48(56-70) to 91(84-107) Fire Damage
{ Desecrated Suffix Modifier ""of Amanamu"" (Tier: 1) }
8(5-10)% increased Spirit Reservation Efficiency of Skills
{ Crafted Suffix Modifier ""of the Essence"" — Speed }
20(20-25)% chance to gain Onslaught on Killing Hits with this Weapon
{ Crafted Suffix Modifier ""of the Essence"" — Attack }
+4(3) to Level of all Attack Skills
--------
Sanctified
");

        Assert.Equal(ItemClass.Crossbow, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Gloom Core", actual.Name);
        Assert.Equal("Elegant Crossbow", actual.TradeItem?.Type);
        Assert.Equal(20, actual.Properties.Quality);
        Assert.Equal(37, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(148, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(373, actual.Properties.FireDamage?.Min);
        Assert.Equal(601, actual.Properties.FireDamage?.Max);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.65, actual.Properties.AttacksPerSecond);
        Assert.Equal(78, actual.Properties.RequiresLevel);
        Assert.Equal(89, actual.Properties.RequiresStrength);
        Assert.Equal(89, actual.Properties.RequiresDexterity);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Equal(81, actual.Properties.ItemLevel);

        // Three fire prefixes are merged by the game; both min and max must be summed.
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Fire Damage", 373, 601);
        Assert.Single(actual.Stats, x => x.Text.StartsWith("Adds") && x.Text.EndsWith("Fire Damage"));

        // Sanctified values can leave a fixed range, e.g. +4(3).
        fixture.AssertHasStat(actual, StatCategory.Crafted, "# to Level of all Attack Skills", 4);
        fixture.AssertHasStat(actual, StatCategory.Crafted, "#% chance to gain Onslaught on Killing Hits with this Weapon", 20);
    }

    [Fact]
    public void MagicTrap()
    {
        var actual = parser.ParseItem(
        @"Item Class: Traps
Rarity: Magic
Heated Basket Trap of the Pupil
--------
Physical Damage: 6-9
Fire Damage: 3-7 (fire)
Critical Hit Chance: 10.00%
Attacks per Second: 1.80
--------
Item Level: 1
--------
Grants Skill: Shrapnel Trap
--------
{ Prefix Modifier ""Heated"" (Tier: 10) — Damage, Elemental, Fire, Attack }
Adds 3(2-4) to 7(5-7) Fire Damage
{ Suffix Modifier ""of the Pupil"" (Tier: 8) — Attribute }
+7(5-8) to Intelligence
");

        Assert.Equal(ItemClass.Trap, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Basket Trap", actual.TradeItem?.Type);
        Assert.Equal(3, actual.Properties.FireDamage?.Min);
        Assert.Equal(7, actual.Properties.FireDamage?.Max);
        Assert.Equal(10, actual.Properties.CriticalHitChance);
        Assert.Equal(1.8, actual.Properties.AttacksPerSecond);
        Assert.Equal(1, actual.Properties.ItemLevel);

        Assert.Equal(6, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(9, actual.Properties.PhysicalDamage?.Max);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Fire Damage", 3, 7);
    }

    [Fact]
    public void EmpyreanContraption()
    {
        var actual = parser.ParseItem(
        @"Item Class: Traps
Rarity: Rare
Empyrean Contraption
Hook Trap
--------
Quality: +8% (augmented)
Physical Damage: 82-134 (augmented)
Lightning Damage: 6-118 (lightning)
Critical Hit Chance: 10.00%
Attacks per Second: 1.70
--------
Requires: Level 76, 87 Dex, 87 Int
--------
Sockets: S S
--------
Item Level: 82
--------
{ Implicit Modifier }
Snares targets Hit
--------
Grants Skill: Shrapnel Trap
--------
{ Prefix Modifier ""Shocking"" (Tier: 4) — Damage, Elemental, Lightning, Attack }
Adds 6(1-8) to 118(117-149) Lightning Damage
{ Prefix Modifier ""Conqueror's"" (Tier: 3) — Damage, Physical, Attack }
59(55-64)% increased Physical Damage
+126(124-149) to Accuracy Rating
{ Prefix Modifier ""Burnished"" (Tier: 8) — Damage, Physical, Attack }
Adds 8(5-8) to 11(9-14) Physical Damage
{ Suffix Modifier ""of the Desperate"" (Tier: 1) — Mana, Physical, Attack }
Leeches 8.21(8-8.9)% of Physical Damage as Mana
{ Suffix Modifier ""of Siphoning"" (Tier: 3) — Mana }
Gain 21(21-27) Mana per enemy killed
{ Suffix Modifier ""of Pyrotechnics"" (Tier: 1) }
+5 to Level of all Trap Skills
");

        Assert.Equal(ItemClass.Trap, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Empyrean Contraption", actual.Name);
        Assert.Equal("Hook Trap", actual.TradeItem?.Type);
        Assert.Equal(82, actual.Properties.ItemLevel);
        Assert.Equal(8, actual.Properties.Quality);
        Assert.Equal(82, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(134, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(6, actual.Properties.LightningDamage?.Min);
        Assert.Equal(118, actual.Properties.LightningDamage?.Max);
        Assert.Equal(10, actual.Properties.CriticalHitChance);
        Assert.Equal(1.7, actual.Properties.AttacksPerSecond);
        Assert.Equal(76, actual.Properties.RequiresLevel);
        Assert.Equal(87, actual.Properties.RequiresDexterity);
        Assert.Equal(87, actual.Properties.RequiresIntelligence);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "# to Level of all Trap Skills", 5);
    }

    [Fact]
    public void Shiversting()
    {
        var actual = parser.ParseItem(
        @"Item Class: Two Hand Swords
Rarity: Unique
Shiversting
Bastard Sword
--------
Physical Damage: 21-39 (augmented)
Cold Damage: 15-32 (cold)
Critical Hit Chance: 5.00%
Attacks per Second: 1.25
--------
Requires: Level 5, 9 Str, 8 Dex
--------
Item Level: 20
--------
Grants Skill: Level 6 Arctic Cyclone
--------
{ Unique Modifier — Damage, Physical, Attack }
78(60-90)% increased Physical Damage
{ Unique Modifier — Damage, Elemental, Cold, Attack }
Adds 15(15-20) to 32(30-40) Cold Damage
{ Unique Modifier — Mana, Physical, Attack }
Leeches 9.04(8-10)% of Physical Damage as Mana
{ Unique Modifier — Elemental, Cold, Ailment }
50% increased Freeze Buildup
{ Unique Modifier — Elemental, Cold, Ailment }
Cannot be Frozen — Unscalable Value
--------
Hrimnor swung wildly, his blade carving chasms
out of flesh. Blood bloomed where it had struck, 
but the rivulets soon hardened to ice, a deathly
frost that would not thaw.
--------
Note: ~price 1 exalted");

        Assert.Equal(ItemClass.TwoHandSword, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Unique, actual.Properties.Rarity);
        Assert.Equal("Shiversting", actual.TradeItem?.Name);
        Assert.Equal("Bastard Sword", actual.TradeItem?.Type);
        Assert.Equal(20, actual.Properties.ItemLevel);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.25, actual.Properties.AttacksPerSecond);
        Assert.Equal(5, actual.Properties.RequiresLevel);
        Assert.Equal(9, actual.Properties.RequiresStrength);
        Assert.Equal(8, actual.Properties.RequiresDexterity);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);

        Assert.Equal(21, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(39, actual.Properties.PhysicalDamage?.Max);
        Assert.Equal(15, actual.Properties.ColdDamage?.Min);
        Assert.Equal(32, actual.Properties.ColdDamage?.Max);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Physical Damage", 78);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Cold Damage", 15, 32);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Leeches #% of Physical Damage as Mana", 9.04);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Freeze Buildup", 50);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Cannot be Frozen");
    }

    [Fact]
    public void GrimSaw()
    {
        var actual = parser.ParseItem(
        @"Item Class: Two Hand Swords
Rarity: Rare
Grim Saw
Regalia Longsword
--------
Quality: +19% (augmented)
Physical Damage: 208-349 (augmented)
Critical Hit Chance: 5.00%
Attacks per Second: 1.45 (augmented)
--------
Requires: Level 58, 68 (unmet) Str, 48 Dex
--------
Sockets: S S 
--------
Item Level: 63
--------
32% increased Physical Damage (rune)
--------
{ Implicit Modifier }
Purifies on Killing Blow
--------
{ Fractured Prefix Modifier ""Consistent"" (Tier: 5) — Attack }
+155(124-167) to Accuracy Rating
{ Prefix Modifier ""Bloodthirsty"" (Tier: 4) — Damage, Physical, Attack }
125(110-134)% increased Physical Damage
{ Prefix Modifier ""Burnished"" (Tier: 8) — Damage, Physical, Attack }
Adds 5(5-8) to 10(9-14) Physical Damage
{ Suffix Modifier ""of Renown"" (Tier: 5) — Attack, Speed }
16(14-16)% increased Attack Speed
{ Suffix Modifier ""of Rage"" (Tier: 4) — Damage, Attack, Critical }
+14(14-16)% to Critical Damage Bonus
{ Suffix Modifier ""of Vanquishing"" (Tier: 4) — Life }
Gain 37(29-40) Life per enemy killed
--------
Fractured Item");

        Assert.Equal(ItemClass.TwoHandSword, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Rare, actual.Properties.Rarity);
        Assert.Equal("Grim Saw", actual.Name);
        Assert.Equal("Regalia Longsword", actual.TradeItem?.Type);
        Assert.Null(actual.TradeItem?.Name);
        Assert.Equal(63, actual.Properties.ItemLevel);
        Assert.True(actual.Properties.Fractured);
        Assert.Equal(19, actual.Properties.Quality);
        Assert.Equal(5, actual.Properties.CriticalHitChance);
        Assert.Equal(1.45, actual.Properties.AttacksPerSecond);
        Assert.Equal(58, actual.Properties.RequiresLevel);
        Assert.Equal(68, actual.Properties.RequiresStrength);
        Assert.Equal(48, actual.Properties.RequiresDexterity);
        fixture.AssertSockets(actual, (0, SocketColour.PoE2), (1, SocketColour.PoE2));
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.PhysicalDamage), actual.Properties.AugmentedProperties);
        Assert.Contains(nameof(ItemProperties.AttacksPerSecond), actual.Properties.AugmentedProperties);

        Assert.Equal(208, actual.Properties.PhysicalDamage?.Min);
        Assert.Equal(349, actual.Properties.PhysicalDamage?.Max);

        fixture.AssertHasStat(actual, StatCategory.Rune, "#% increased Physical Damage", 32);
        fixture.AssertHasStat(actual, StatCategory.Implicit, "Purifies on Killing Blow");
        fixture.AssertHasStat(actual, StatCategory.Fractured, "# to Accuracy Rating", 155);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Physical Damage", 125);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Adds # to # Physical Damage", 5, 10);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Attack Speed", 16);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% to Critical Damage Bonus", 14);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "Gain # Life per enemy killed", 37);
    }
}
