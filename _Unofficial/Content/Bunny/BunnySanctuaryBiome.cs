using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Items;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Tiles;
using AAModClassic.Music;
using System;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny
{
    public class BunnySanctuaryBiome : ModBiome
    {
        public override bool IsBiomeActive(Player player) => BunnySanctuarySystem.IsEnoughBunnySanctuaryTiles() && !player.ZoneCorrupt && !player.ZoneCrimson;

        public override int Music => MusicManagementSystem.MusicSlots["BunnySanctuary"];

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
    }

    public class BunnySanctuarySystem : ModSystem
    {
        private static readonly int[] BunnySanctuaryTileIDs =
        [
            ModContent.TileType<BunnyBurrow_Tile>(),
            ModContent.TileType<Carrot_Tile>(),
            ModContent.TileType<CarrotSprout_Tile>(),
            TileID.WaterFountain
        ];

        public static bool IsEnoughBunnySanctuaryTiles() => hasBunnyBurrow && bunnySanctuaryTileCount > 16 && bunnySanctuaryTileVariety >= 2;

        private static int bunnySanctuaryTileCount = 0;
        private static int bunnySanctuaryTileVariety = 0;
        private static bool hasBunnyBurrow = false;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            bunnySanctuaryTileCount = 0;
            bunnySanctuaryTileVariety = 0;
            hasBunnyBurrow = tileCounts[ModContent.TileType<BunnyBurrow_Tile>()] > 0;
            foreach (int type in BunnySanctuaryTileIDs)
            {
                int count = tileCounts[type];
                if (count > 0) 
                {
                    bunnySanctuaryTileCount += count;
                    bunnySanctuaryTileVariety++;
                }
            }
        }
    }
}
