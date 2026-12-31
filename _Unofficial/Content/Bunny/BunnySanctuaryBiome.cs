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
            ItemID.BunnyStatue,
            ModContent.TileType<BunnyBurrow_Tile>()
        ];

        public static bool IsEnoughBunnySanctuaryTiles() => bunnySanctuaryTileCount > 10;

        private static int bunnySanctuaryTileCount = 0;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            bunnySanctuaryTileCount = 0;
            foreach(int type in BunnySanctuaryTileIDs)
                bunnySanctuaryTileCount += tileCounts[type];
        }
    }
}
