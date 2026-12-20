using NeoParacosm.Core.Systems.TerrorMode;
using System.Collections.Generic;
using System.Linq;
using Terraria.Utilities;
using static Terraria.ID.ItemID;

namespace NeoParacosm.Core.Systems.Recipes;

public class RecipeRandomizer : ModSystem
{
    string playedID => Main.clientUUID; // Player ID makes each recipe unique and is kept the same every reload

    public override void PostAddRecipes()
    {
        /*if (!TerrorClientConfigs.clientConfig.EnableRecipeRandomizer) return;
        foreach (Recipe recipe in Main.recipe)
        {
            AddItemToProgressionList(recipe);

            RandomizePreHMRecipes(recipe);
            RandomizeEarlyHMRecipes(recipe);
        }*/
    }

    void AddItemToProgressionList(Recipe recipe)
    {
        Item item = recipe.createItem;
        if (ItemLists.ItemBlacklist.Contains(item.type)) return;
        if (item.damage <= 0 || ItemLists.PreHM_Items.Contains(item.type)) return;
        if (item.damage < 30 && item.rare <= ItemRarityID.Green)
        {
            ItemLists.PreHM_Items.Add(item.type); // Adding potentially missed and modded items to the list
        }
        else if (item.damage < 60 && item.rare <= ItemRarityID.LightPurple)
        {
            ItemLists.HM_Items.Add(item.type);
        }
    }

    void RandomizePreHMRecipes(Recipe recipe)
    {
        int itemType = recipe.createItem.type;
        if (ItemLists.PreHM_Items.Contains(itemType))
        {
            UnifiedRandom random = GetUnifiedRandomForRecipe(itemType);
            int numOfIngredients = GetNewIngredientAmount(random);
            List<int> itemIDs = GetRandomItemIDs(random, numOfIngredients, false);
            for (int i = 0; i < numOfIngredients; i++)
            {
                int itemID = itemIDs[i];
                if (!ItemIsValidIngredient(itemType, itemID)) itemID = ItemID.GlowingMushroom; // Should prevent an item from becoming its own ingredient
                int ingredientMaxStack = ContentSamples.ItemsByType[itemID].maxStack;
                int stackCount = 1;
                if (ingredientMaxStack > 1) stackCount = random.Next(4, 16);
                recipe.AddIngredient(itemID, stackCount);
            }
        }
    }

    void RandomizeEarlyHMRecipes(Recipe recipe)
    {
        int itemType = recipe.createItem.type;
        if (ItemLists.HM_Items.Contains(itemType))
        {
            UnifiedRandom random = GetUnifiedRandomForRecipe(itemType);
            int numOfIngredients = GetNewIngredientAmount(random);
            List<int> itemIDs = GetRandomItemIDs(random, numOfIngredients, true);
            for (int i = 0; i < numOfIngredients; i++)
            {
                int itemID = itemIDs[i];
                if (!ItemIsValidIngredient(itemType, itemID)) itemID = ItemID.GlowingMushroom; // Should prevent an item from becoming its own ingredient
                int ingredientMaxStack = ContentSamples.ItemsByType[itemID].maxStack;
                int stackCount = 1;
                if (ingredientMaxStack > 1) stackCount = random.Next(4, 16);
                recipe.AddIngredient(itemID, stackCount);
            }
        }
    }


    bool ItemIsValidIngredient(int resultID, int ingredientID)
    {
        bool valid = (resultID != ingredientID)
            && !Main.recipe.Any(rec => rec.createItem.type == ingredientID && rec.requiredTile.Contains(resultID));
        return valid;
    }

    int GetSeedForRandom(int recipeItemID)
    {
        int seedRand = 148259367; // some random number idk lol
        if (Main.netMode != NetmodeID.Server)
        {
            IEnumerable<int> playerIDASCII_Collection = playedID.Select(character => (int)character); // convert to ASCII values so the ID is only numbers
            string playedIDASCII = string.Join("", playerIDASCII_Collection); // Join collection elements into string
            seedRand = int.Parse(playedIDASCII.Substring(0, 7));  // Seed for random is comprised of the first 7 numbers of the player ID +
        }

        seedRand += recipeItemID;                                 // the id of the item whose recipe is being randomized
        return seedRand;
    }

    UnifiedRandom GetUnifiedRandomForRecipe(int recipeItemID)
    {
        UnifiedRandom random = new UnifiedRandom(GetSeedForRandom(recipeItemID));
        return random;
    }

    List<int> GetRandomItemIDs(UnifiedRandom random, int amount, bool hardmode)
    {
        List<int> itemIDs = new List<int>();
        List<int> collection = !hardmode ? ItemLists.PreHM_Materials.ToList() : ItemLists.HM_Materials.Union(ItemLists.PreHM_Materials).ToList();
        for (int i = 0; i < amount; i++)
        {
            int itemID = random.NextFromCollection(collection);

            itemIDs.Add(itemID);
        }
        return itemIDs;
    }

    int GetNewIngredientAmount(UnifiedRandom random)
    {
        int ingredientAmount = random.Next(1, 5);
        return ingredientAmount;
    }
}

public class ItemLists
{
    public static HashSet<int> ItemBlacklist { get; private set; } = new HashSet<int>()
    {
        MoltenPickaxe, NightmarePickaxe, DeathbringerPickaxe, CobaltDrill, PalladiumPickaxe, OrichalcumDrill, MythrilPickaxe, PickaxeAxe, Drax
    };

    public static HashSet<int> PreHM_Items { get; private set; } = new HashSet<int>()
    {
        /* Pickaxes */ CactusPickaxe, CopperPickaxe, IronPickaxe, TinPickaxe, LeadPickaxe, SilverPickaxe, TungstenPickaxe, GoldPickaxe, PlatinumPickaxe, BonePickaxe, ReaverShark, FossilPickaxe,
        /* Axes */ CopperAxe, IronAxe, TinAxe, GoldAxe, PlatinumAxe, LeadAxe, SilverAxe, TungstenAxe, SawtoothShark, WarAxeoftheNight, BloodLustCluster, LucyTheAxe,
        /* Hammers */ WoodenHammer, CopperHammer, IronHammer, TinHammer, GoldHammer, PlatinumHammer, LeadHammer, SilverHammer, TungstenHammer, FleshGrinder, TheBreaker, EbonwoodHammer, ShadewoodHammer, AshWoodHammer, MoltenHamaxe, MeteorHamaxe, Rockfish,
        /* Hooks */ GrapplingHook, AmberHook, AmethystHook, TopazHook, DiamondHook, EmeraldHook, SapphireHook, WebSlinger, RubyHook, IvyWhip,
        /* Misc Tools */ GravediggerShovel, Umbrella, TragicUmbrella, IceMirror, MagicMirror, Sickle, StaffofRegrowth, EmptyBucket, LavaBucket, WaterBucket, HoneyBucket, BreathingReed, BugNet, FireproofBugNet, Binoculars, ChumBucket, FlareGun, DirtRod, BoneWand, LivingWoodWand, LeafWand, LivingMahoganyLeafWand, LivingMahoganyWand, HiveWand, MysticCoilSnake,
    

        /* Swords */ Swordfish, CopperShortsword, CopperBroadsword, WoodenSword, GoldBroadsword, GoldShortsword, PlatinumShortsword, PlatinumBroadsword, SilverBroadsword, SilverShortsword, TungstenBroadsword, TungstenShortsword, LeadShortsword, LeadBroadsword, IronShortsword, IronBroadsword, TinShortsword, TinBroadsword, CactusSword, EbonwoodSword, ShadewoodSword, ZombieArm, Ruler, AshWoodSword, AntlionClaw, BoneSword, Gladius, IceBlade, BatBat, TentacleSpike, LightsBane, BloodButcherer, BladeofGrass, Muramasa, Starfury, EnchantedSword, BluePhaseblade, BeeKeeper, NightsEdge, 
        /* Spears */ Spear, Trident, TheRottedFork, ThunderSpear,
        /* Boomerangs */ WoodenBoomerang, EnchantedBoomerang, Trimarang, IceBoomerang, Flamarang, ThornChakram, Shroomerang,
        /* Yoyos */ WoodYoyo,

        /* Bows */  WoodenBow, SilverBow, TungstenBow, BloodRainBow, BeesKnees, ShadewoodBow, EbonwoodBow, GoldBow, PlatinumBow, CopperBow, TinBow, LeadBow, IronBow, TendonBow, DemonBow,
        /* Guns */ FlintlockPistol, Minishark, Handgun, PhoenixBlaster, Boomstick, Musket, TheUndertaker, Revolver, QuadBarrelShotgun, PewMaticHorn, Sandgun, Blowpipe, Harpoon, SnowballCannon, StarCannon,
        /* Throwing */ Shuriken, ThrowingKnife, PoisonedKnife, Snowball, FrostDaggerfish, Javelin, BoneJavelin, BoneDagger, SpikyBall, MolotovCocktail, Grenade, StickyGrenade, BouncyGrenade, Bomb, StickyBomb, Dynamite, StickyDynamite,

        /* Wands */ WandofSparking, WandofFrosting, ThunderStaff, AmberStaff, AmethystStaff, TopazStaff, SapphireStaff, EmeraldStaff, RubyStaff, DiamondStaff, MagicMissile, Vilethorn, CrimsonRod, WeatherPain,
        /* Magic Guns */ ZapinatorGray, SpaceGun, BeeGun,
        /* Tomes */ WaterBolt, DemonScythe, BookofSkulls,

        /* Minions */ BabyBirdStaff, SlimeStaff, FlinxStaff, ImpStaff, HornetStaff, VampireFrogStaff, AbigailsFlower,
        /* Whips */ BlandWhip, BoneWhip, ThornWhip,


        /* Movement */ SpectreBoots, LightningBoots, FrostsparkBoots, TerrasparkBoots, LavaWaders, ObsidianWaterWalkingBoots, AmphibianBoots, FrogGear, FrogFlipper, BalloonPufferfish, WhiteHorseshoeBalloon, YellowHorseshoeBalloon, FartInABalloon, BlueHorseshoeBalloon, BundleofBalloons, BlizzardinaBalloon, SandstorminaBalloon, CloudinaBalloon, ArcticDivingGear, JellyfishDivingGear, TigerClimbingGear, FairyBoots, Magiluminescence, MoltenCharm, ObsidianSkull, ObsidianHorseshoe, Aglet, AnkletoftheWind, IceSkates,
        /* Combat */ FeralClaws, BandofStarpower, CelestialMagnet, CelestialCuffs, MagicCuffs, MagnetFlower, ManaFlower, BeeCloak, ObsidianShield, WhiteString,


        /* Armor */ CopperHelmet, CopperChainmail, CopperGreaves, TinHelmet, TinChainmail, TinGreaves, LeadHelmet, LeadAnvil, LeadGreaves, SilverHelmet, SilverChainmail, SilverGreaves, TungstenHelmet, TungstenChainmail, TungstenGreaves, GoldHelmet, GoldChainmail, GoldGreaves, PlatinumHelmet, PlatinumChainmail, PlatinumGreaves, IronHelmet, IronChainmail, IronGreaves, FossilHelm, FossilPants, FossilShirt,
                    ShadowHelmet, ShadowGreaves, ShadowScalemail, CrimsonHelmet, CrimsonGreaves, CrimsonScalemail, MoltenHelmet, MoltenGreaves, MoltenBreastplate, Robe, FlinxFurCoat, NecroBreastplate, NecroGreaves, NecroHelmet, BeeHeadgear, BeeBreastplate, BeeGreaves, ObsidianHelm, ObsidianPants, ObsidianShirt, MeteorHelmet, MeteorLeggings, MeteorSuit, JunglePants, JungleShirt, JungleHat, CactusHelmet, CactusLeggings, CactusBreastplate, Robe, AmberRobe, AmethystRobe, EmeraldRobe, SapphireRobe, DiamondRobe, TopazRobe, RubyRobe,


        /* Crafting Stations */ Furnace, WorkBench, IronAnvil, LeadAnvil, Loom, Sawmill, Bottle, HeavyWorkBench, Keg,
        /* Tiles */ WoodenChair, WoodenDoor, WoodenTable, Campfire, HeartLantern,
        /* Misc */ Torch, WoodenArrow, MagicMirror, 

        /* Potions */ IronskinPotion, SwiftnessPotion, RegenerationPotion, ThornsPotion, SpelunkerPotion, MiningPotion, HunterPotion, ManaRegenerationPotion, MagicPowerPotion, SummoningPotion

    };

    public static HashSet<int> PreHM_Materials { get; private set; } = new HashSet<int>()
    {
        /* Materials */ AntlionMandible, Lens, Stinger, Vine, JungleSpores, Silk, Cobweb, Bone, BeeWax, ShadowScale, TissueSample, Vertebrae, RottenChunk, Feather, Gel, FlinxFur, Leather,
        /* Bars */ IronBar, TinBar, GoldBar, PlatinumBar, CrimtaneBar, MeteoriteBar, HellstoneBar, LeadBar, SilverBar, TungstenBar, CopperBar, DemoniteBar,
        /* Ores */ IronOre, TinOre, GoldOre, PlatinumOre, CrimtaneOre, Meteorite, Hellstone, LeadOre, SilverOre, TungstenOre, CopperOre, Obsidian, DemoniteOre,
        /* Gems */ Ruby, Sapphire, Topaz, Amber, Diamond, Emerald, Amethyst,
        /* Herbs */ Daybloom, Waterleaf, Blinkroot, Moonglow, Deathweed, Shiverthorn, Fireblossom,
        /* Seeds */ DaybloomSeeds, WaterleafSeeds, BlinkrootSeeds, MoonglowSeeds, DeathweedSeeds, ShiverthornSeeds, FireblossomSeeds,
        /* Blocks */ Wood, StoneBlock, GrayBrick, Snowball, SnowBlock, IceBlock, SandBlock, HardenedSand, DesertFossil, FossilOre, DirtBlock, Glass,
        /* Misc */ EmptyBucket, LavaBucket, HoneyBucket, WaterBucket,
        /* Special */ IllegalGunParts
    };


    public static HashSet<int> HM_Items { get; private set; } = new HashSet<int>()
    {
        /* Swords */ PearlwoodSword, PalladiumSword, CobaltSword, MythrilSword, OrichalcumSword, AdamantiteSword, TitaniumSword, ChlorophyteClaymore, ChlorophyteSaber, Excalibur, TrueExcalibur, TrueNightsEdge,
        /* Yoyos/Maces/Boomerangs */ DaoofPow, Chik, LightDisc,
        /* Spears */ CobaltNaginata, PalladiumPike, MythrilHalberd, OrichalcumHalberd, TitaniumTrident, AdamantiteGlaive, Gungnir, ChlorophytePartisan,
        
        /* Bows */ CobaltRepeater, PalladiumRepeater, MythrilRepeater, OrichalcumRepeater, AdamantiteRepeater, TitaniumRepeater, ChlorophyteShotbow, HallowedRepeater,
        /* Guns */ Megashark, OnyxBlaster, DartRifle, DartPistol, CrystalBullet, HolyArrow, CursedBullet, IchorArrow, IchorBullet, ChlorophyteBullet,
        /* Special */ SuperStarCannon, Flamethrower,

        /* Magic icba */ SkyFracture, MeteorStaff, CrystalStorm, VenomStaff, RainbowRod, CursedFlames, GoldenShower, SpiritFlame, MagicalHarp,

        /* Minion */ SpiderStaff, QueenSpiderStaff, OpticStaff,

        /* Armor */ CobaltHelmet, CobaltLeggings, CobaltBreastplate, PalladiumHelmet, PalladiumLeggings, PalladiumBreastplate, TitaniumHelmet, TitaniumLeggings, TitaniumBreastplate, AdamantiteHelmet, AdamantiteLeggings, AdamantiteBreastplate,
        MythrilHelmet, MythrilGreaves, MythrilChainmail, OrichalcumHelmet, OrichalcumLeggings, OrichalcumBreastplate, PalladiumMask, CobaltMask, TitaniumMask, AdamantiteMask, MythrilHood, OrichalcumMask, OrichalcumHeadgear, MythrilHat, CobaltHat, AdamantiteHeadgear, TitaniumHeadgear, PalladiumHeadgear, SpiderMask, SpiderBreastplate, SpiderGreaves,
        ShroomiteBreastplate, ShroomiteLeggings, ShroomiteHeadgear, ShroomiteHelmet, ShroomiteMask, SpectreHood, SpectreMask, SpectrePants, SpectreRobe, TurtleHelmet, TurtleLeggings, TurtleScaleMail, BeetleHelmet, BeetleShell, BeetleScaleMail, BeetleLeggings,
        /* Accessories */ MasterNinjaGear, MoonShell, CelestialShell, CelestialEmblem, AvengerEmblem, SniperScope, ReconScope, MechanicalGlove, BerserkerGlove, HeroShield, FrozenShield, CelestialStone, StarVeil, CharmofMyths, FireGauntlet, MoltenQuiver, PowerGlove, PapyrusScarab,
        FairyWings, TatteredFairyWings, AngelWings, DemonWings, FrozenWings, FlameWings, BoneWings, HarpyWings,

        /* Potions*/ EndurancePotion, LifeforcePotion

    };

    public static HashSet<int> HM_Materials { get; private set; } = new HashSet<int>()
    {
        /* Bars */ CobaltBar, PalladiumBar, AdamantiteBar, TitaniumBar, MythrilBar, OrichalcumBar,
        /* Ores */ CobaltOre, PalladiumOre, AdamantiteOre, TitaniumOre, MythrilOre, OrichalcumOre,
        /* Materials */ AncientCloth, SoulofNight, SoulofFlight, SoulofLight, SoulofFright, SoulofSight, SoulofMight, DarkShard, LightShard, PixieDust, UnicornHorn, SpiderFang, WormTooth, TurtleShell, FrostCore, AncientBattleArmorMaterial, CursedFlame, Ichor, 
        /* Blocks */ Pearlwood, PearlstoneBlock, PearlsandBlock, PinkIceBlock,
    };
}
