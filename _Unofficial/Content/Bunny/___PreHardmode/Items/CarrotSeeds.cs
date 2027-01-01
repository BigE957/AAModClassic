using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Items
{
    public class CarrotSeeds : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CarrotSprout_Tile>());
            Item.width = 22;
            Item.height = 18;
            Item.shopCustomPrice = 1000;
            Item.value = 0;
        }
    }

    public class CarrotSprout_Tile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileNoFail[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
            HitSound = SoundID.Grass;
            DustType = DustID.Grass;

            TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
            TileObjectData.newTile.AnchorValidTiles = [TileID.Grass, TileID.HallowedGrass, TileID.JungleGrass];
            TileObjectData.newTile.AnchorAlternateTiles = [TileID.ClayPot, TileID.PlanterBox];
            TileObjectData.addTile(Type);

            AddMapEntry(Color.Orange, ModContent.GetInstance<Carrot>().DisplayName);
        }

        public override bool CanPlace(int i, int j)
        {
            Tile tileSafely = Framing.GetTileSafely(i, j);
            if (!tileSafely.HasTile)
            {
                return true;
            }

            int tileType = tileSafely.TileType;
            if (tileType == ModContent.TileType<Carrot_Tile>())
                return true;

            if (Main.tileCut[tileType] || TileID.Sets.BreakableWhenPlacing[tileType] || tileType == 373 || tileType == 374 || tileType == 375 || tileType == 461)
            {
                bool num = tileType == 3 || tileType == 73;
                bool flag = tileType >= TileID.Count && (Main.tileCut[tileType] || TileID.Sets.BreakableWhenPlacing[tileType]);
                bool flag2 = Main.tileAlch[tileType] && WorldGen.IsHarvestableHerbWithSeed(tileType, tileSafely.TileFrameX / 18);
                if (num || flag || flag2)
                {
                    WorldGen.KillTile(i, j);
                    if (!tileSafely.HasTile && Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, i, j);

                    return true;
                }
            }

            return false;
        }

        public override void RandomUpdate(int i, int j)
        {
            Tile tileSafely = Framing.GetTileSafely(i, j);
            if (Main.rand.NextBool())
            {
                tileSafely.ResetToType((ushort)ModContent.TileType<Carrot_Tile>());
                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    NetMessage.SendTileSquare(-1, i, j, 1);
                }
            }
        }

        public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
        {
            spriteEffects = ((i % 2 == 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
        }

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY = -2;
        }
    }
}
