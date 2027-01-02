using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using AAModClassic._Content.Terrarium.Buffs;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Items;
using AAModClassic.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Tiles
{
    public class SanctuaryHeart_Tile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLighted[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.StyleHorizontal = true;

            ModTileEntity te = ModContent.GetInstance<SanctuaryHeart_TileEntity>();
            TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook(te.Hook_AfterPlacement, -1, 0, true);

            TileObjectData.addTile(Type);

            DustType = DustID.Terra;

            AddMapEntry(Color.LimeGreen);
        }

        public override void MouseOver(int i, int j)
        {
            Main.LocalPlayer.cursorItemIconEnabled = true;
            Main.LocalPlayer.cursorItemIconID = ModContent.ItemType<SanctuaryHeart>();
        }

        public override bool RightClick(int i, int j)
        {
            int x = i - (Main.tile[i, j].TileFrameX / 18 % 3);
            int y = j - (Main.tile[i, j].TileFrameY / 18 % 4);

            if (TileEntity.ByPosition.TryGetValue(new(x, y), out TileEntity te) && te is SanctuaryHeart_TileEntity heartTE)
            {
                RajahReputationPlayer repPlayer = Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>();

                bool activate = !heartTE.IsSanctuaryActive;

                if (repPlayer.Reputation <= RajahReputation.Evil)
                {
                    if (!repPlayer.HasActivatedBunnySanctuary && activate && heartTE.CheckRequirements(out _))
                    {
                        // Spawn Rajah and have him confront the player on why they're making this. Redemption possible for Evil players but not Irredeemable(?)
                    }
                    else
                    {
                        Main.NewText("The Sanctuary Heart burns to the touch.", Color.Green);
                        Main.LocalPlayer.Hurt(PlayerDeathReason.ByCustomReason(Language.GetText("Mods.AAModClassic.DeathReasons.SanctuaryHeartRebuke").ToNetworkText(Main.LocalPlayer.name)), 50, MathF.Sign(Main.LocalPlayer.Center.X - heartTE.Center.X), cooldownCounter: 0, dodgeable: false, armorPenetration: 9999);
                        Main.LocalPlayer.AddBuff(ModContent.BuffType<Terrablaze_Buff>(), 300);
                    }
                    return true;
                }

                if (activate && !heartTE.CheckRequirements(out string reason))
                {
                    Main.NewText(reason, Color.Orange);
                    return true;
                }

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    AANet.SendNetMessage<ToggleSanctuaryPacket>(heartTE.ID, activate);
                else
                    heartTE.SetActive(activate);

                if(activate)
                {
                    if (!repPlayer.HasActivatedBunnySanctuary)
                    {
                        Main.LocalPlayer.ModifyRajahReputation(0.2f);
                        if(repPlayer.Reputation == RajahReputation.Dubious || repPlayer.Reputation == RajahReputation.Evil)
                        {
                            // Spawn Rajah and have him offer forgiveness to a dubious/evil player
                        }
                    }
                    Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().HasActivatedBunnySanctuary = true;
                }
            }
            NetMessage.SendTileSquare(-1, x, y + 1, 3);
            return true;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if(closer && TileEntity.ByPosition.TryGetValue(new(i, j), out TileEntity te) && te is SanctuaryHeart_TileEntity heartTE && heartTE.IsSanctuaryActive)
            {
                int dustType = 163;
                Vector2 topLeft = new Point(i, j).ToWorldCoordinates(0, 0);
                Vector2 center = heartTE.Center - Vector2.UnitY * MathHelper.Lerp(8, 24, MathF.Sin(heartTE.Time / 24f) / 2f * 0.5f);
                if (Main.rand.NextBool(4))
                {
                    Vector2 offset = new(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                    float speed = Main.rand.Next(3, 9);
                    offset.Normalize();
                    int dust = Dust.NewDust(topLeft, 56, 72, dustType, 0f, 0f, 100);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].position = center + offset * heartTE.Radius;
                    if (Main.rand.NextBool(8))
                    {
                        Main.dust[dust].velocity = offset * (0f - speed) * 3f;
                        Main.dust[dust].scale += 0.5f;
                    }
                    else
                    {
                        Main.dust[dust].velocity = offset * (0f - speed);
                    }
                }
                if (Main.rand.NextBool(2))
                {
                    Vector2 offsetDir = new(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                    float speed = Main.rand.NextFloat(5, 8);
                    offsetDir.Normalize();
                    int dust = Dust.NewDust(topLeft, 56, 72, dustType, 0f, 0f, 100, default, 1.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].position = center + offsetDir * 96f;
                    Main.dust[dust].velocity = offsetDir * -speed;
                }
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
            Point16 topLeft = new(i - tile.TileFrameX / 18 % 3, j - tile.TileFrameY / 18 % 4);

            if (TileEntity.ByPosition.TryGetValue(topLeft, out TileEntity te) && te is SanctuaryHeart_TileEntity heartTE)
            {
                if (heartTE.IsSanctuaryActive)
                {
                    r = 0.2f;
                    g = 0.8f;
                    b = 0.2f;
                }
                else
                {
                    r = 0f;
                    g = 0f;
                    b = 0f;
                }
            }
        }

        public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
        {
            Tile tile = Main.tile[i, j];
            Point16 topLeft = new(i - tile.TileFrameX / 18 % 3, j - tile.TileFrameY / 18 % 4);

            if (TileEntity.ByPosition.TryGetValue(topLeft, out TileEntity te) && te is SanctuaryHeart_TileEntity heartTE && heartTE.IsSanctuaryActive)
                frameXOffset = 54;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            ModContent.GetInstance<SanctuaryHeart_TileEntity>().Kill(i, j);
        }
    }

    public class SanctuaryHeart_TileEntity : ModTileEntity
    {
        private bool isSanctuaryActive = false;
        public bool IsSanctuaryActive => isSanctuaryActive;
        public float Radius = 0f;
        private int time = 0;
        public int Time => time;
        public Vector2 Center => Position.ToWorldCoordinates(24, 28);

        public override bool IsTileValidForEntity(int x, int y)
        {
            Tile tile = Main.tile[x, y];

            if (!tile.HasTile || tile.TileType != ModContent.TileType<SanctuaryHeart_Tile>())
                return false;

            int style = 0, alt = 0;
            TileObjectData.GetTileInfo(tile, ref style, ref alt);
            TileObjectData data = TileObjectData.GetTileData(tile.TileType, style, alt);

            if (data == null)
                return false;

            int sheetSquare = 16 + data.CoordinatePadding;
            int FrameX = tile.TileFrameX / sheetSquare % data.Width;
            int FrameY = tile.TileFrameY / sheetSquare % data.Height;

            return tile.HasTile && tile.TileType == ModContent.TileType<SanctuaryHeart_Tile>() && FrameX == 0 && FrameY == 0;
        }

        public override int Hook_AfterPlacement(int i, int j, int type, int style, int direction, int alternate)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(Main.myPlayer, i, j, 3, 3);
                NetMessage.SendData(MessageID.TileEntityPlacement, -1, -1, null, i, j, Type);
                return -1;
            }
            return Place(i, j);
        }

        public override void OnNetPlace() => NetMessage.SendData(MessageID.TileEntitySharing, -1, -1, null, ID, Position.X, Position.Y);

        public override void Update()
        {
            if (IsSanctuaryActive && Main.GameUpdateCount % 60 == 0 && !CheckRequirements(out _))
                SetActive(false);

            if (isSanctuaryActive)
                time++;
            else
                time = 0;

            Radius = 300f;
            if (time >= 100f)
            {
                Radius = MathHelper.Lerp(300f, 600f, (time - 100f) / 200f);
            }
            if (Radius > 600f)
            {
                Radius = 600f;
            }

            if (time >= 30f)
            {
                if (time % 10f == 0f)
                {
                    foreach (NPC npc in Main.ActiveNPCs)
                    {
                        if (npc.type == NPCID.TargetDummy || Center.Distance(npc.Center) > Radius)
                            continue;

                        if (npc.friendly || npc.CountsAsACritter)
                        {
                            if (npc.FindBuffIndex(BuffID.DryadsWard) != -1 && npc.buffTime[npc.FindBuffIndex(BuffID.DryadsWard)] > 20)
                                continue;

                            npc.AddBuff(BuffID.DryadsWard, 120);
                        }
                        else
                        {
                            if (npc.FindBuffIndex(BuffID.DryadsWardDebuff) != -1 && npc.buffTime[npc.FindBuffIndex(BuffID.DryadsWardDebuff)] > 20)
                                continue;

                            if (npc.lifeMax > 5 && !npc.dontTakeDamage && (npc.dryadBane || Collision.CanHit(Center, 1, 1, npc.position, npc.width, npc.height)))
                            {
                                npc.AddBuff(BuffID.DryadsWardDebuff, 120);
                                npc.AddBuff(BuffID.Confused, 120);
                            }
                        }
                    }
                }

                foreach (Player player in Main.ActivePlayers)
                {
                    if (!player.dead && Center.Distance(player.Center) <= Radius)
                    {
                        if (Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().Reputation >= RajahReputation.Dubious)
                        {
                            if(Main.LocalPlayer.FindBuffIndex(BuffID.DryadsWard) == -1)
                                player.AddBuff(BuffID.DryadsWard, 120);
                        }
                        else
                        {
                            int debuff = ModContent.BuffType<Terrablaze_Buff>();
                            if (Main.LocalPlayer.FindBuffIndex(debuff) == -1)
                                player.AddBuff(debuff, 120);
                        }
                    }
                }
            }

        }

        public const int ScanRadius = 38;

        public bool CheckRequirements(out string reason)
        {
            int burrow = ModContent.TileType<BunnyBurrow_Tile>();
            int[] valid = [
                burrow, 
                ModContent.TileType<Carrot_Tile>(),
                ModContent.TileType<CarrotSprout_Tile>(), 
                TileID.WaterFountain
            ];
            int[] counts = new int[valid.Length];
            Point c = Center.ToTileCoordinates();

            for (int x = c.X - ScanRadius; x <= c.X + ScanRadius; x++)
                for (int y = c.Y - ScanRadius; y <= c.Y + ScanRadius; y++)
                {
                    int dx = x - c.X, dy = y - c.Y;
                    if (dx * dx + dy * dy > ScanRadius * ScanRadius || !WorldGen.InWorld(x, y))
                        continue;

                    Tile tile = Main.tile[x, y];
                    int index = tile.HasTile ? Array.IndexOf(valid, tile.TileType) : -1;
                    if (index >= 0)
                        counts[index]++;
                }

            int total = 0, variety = 0;
            foreach (int n in counts)
            {
                total += n;
                if (n > 0) variety++;
            }

            reason = counts[0] == 0 ? "The sanctuary needs a bunny burrow."
                   : total <= 16 ? "There aren't enough sanctuary tiles nearby."
                   : variety < 2 ? "The sanctuary needs more variety."
                   : null;
            return reason == null;
        }

        public void SetActive(bool active)
        {
            isSanctuaryActive = active && CheckRequirements(out _);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.TileEntitySharing, -1, -1, null, ID, Position.X, Position.Y);
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(isSanctuaryActive);
            writer.Write(time);
        }

        public override void NetReceive(BinaryReader reader)
        {
            isSanctuaryActive = reader.ReadBoolean();
            time = reader.ReadInt32();
        }

        public override void SaveData(TagCompound tag) => tag["active"] = isSanctuaryActive;
        
        public override void LoadData(TagCompound tag) => isSanctuaryActive = tag.GetBool("active");
    }

    public sealed class ToggleSanctuaryPacket : AAPacket
    {
        protected override void Write(BinaryWriter w, object[] args)
        {
            w.Write((int)args[0]);  // tileEntityID
            w.Write((bool)args[1]); // activate
        }

        public override void HandlePacket(BinaryReader reader, int sender)
        {
            int id = reader.ReadInt32();
            bool activate = reader.ReadBoolean();

            if (Main.netMode == NetmodeID.Server
                && TileEntity.ByID.TryGetValue(id, out TileEntity te)
                && te is SanctuaryHeart_TileEntity heart)
            {
                heart.SetActive(activate);
            }
        }
    }

    public class SanctuaryHeartSystem : ModSystem
    {
        public override void Load()
        {
            On_Main.DoDraw_DrawNPCsOverTiles += DrawCrystal;
            On_Main.DrawInfernoRings += DrawSanctuaryRadius;
        }

        private void DrawSanctuaryRadius(On_Main.orig_DrawInfernoRings orig, Main self)
        {
            foreach (TileEntity entity in TileEntity.ByPosition.Values)
            {
                if (entity is SanctuaryHeart_TileEntity heartTE && heartTE.IsSanctuaryActive)
                    DrawDryadsWard(Main.spriteBatch, heartTE.Center, heartTE.Time, heartTE.Radius);
            }

            orig(self);
        }

        private void DrawCrystal(On_Main.orig_DoDraw_DrawNPCsOverTiles orig, Main self)
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, Main.Rasterizer, null, Main.Transform);

            foreach (TileEntity entity in TileEntity.ByPosition.Values)
            {
                if (entity is SanctuaryHeart_TileEntity heartTE && heartTE.IsSanctuaryActive)
                {
                    Texture2D tex = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/LostKeep/_Hardmode/NPCs/__BossBiomiteCore/BiomiteCore").Value;
                    Rectangle frame = tex.Frame(1, 8, 0, (heartTE.Time / 6) % 8);
                    Vector2 origin = frame.Size() * 0.5f;

                    float sinusoidalOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * (Math.PI * 2) / 5);
                    Vector2 drawingPosition = heartTE.Center + new Vector2(0f, sinusoidalOffset * 4f - 4f);

                    Color color = Color.LimeGreen;

                    Main.spriteBatch.Draw(tex, drawingPosition - Main.screenPosition, frame, color, 0f, origin, 1f, 0, 0);

                    float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / 1f) * 0.2f + 0.8f;
                    Color shadowColor = Color.Lime * 0.1f * scale;
                    for (float shadowPos = 0f; shadowPos < 1f; shadowPos += 1f / 6f)
                    {
                        Main.spriteBatch.Draw(tex, drawingPosition - Main.screenPosition + ((float)Math.PI * 2f * shadowPos).ToRotationVector2() * (6f + sinusoidalOffset * 2f), frame, shadowColor, 0f, origin, 1f, SpriteEffects.None, 0f);
                    }
                }
            }
            Main.spriteBatch.End();

            orig(self);
        }

        private static void DrawDryadsWard(SpriteBatch spriteBatch, Vector2 center, int Time, float radius)
        {
            Texture2D texture = TextureAssets.Projectile[ProjectileID.DryadsWardCircle].Value;
            int frameY = (int)(Time / 6f);
            Vector2 baseOffset = Vector2.UnitX * -radius;
            float rotation = Time * MathHelper.Pi / 300f;
            float scale = MathHelper.Clamp(Time / 100f, 0f, 1f);

            for (int i = 0; i < 10f; i++)
            {
                Rectangle frame = texture.Frame(1, 5, 0, (frameY + i) % 5);
                float drawRotation = rotation + MathHelper.Pi / 5f * i;
                Vector2 drawPosition = baseOffset.RotatedBy(drawRotation) * 0.9f + center;
                Color drawColor = Color.Lerp(Lighting.GetColor(drawPosition.ToTileCoordinates()), Color.White, 0.75f);
                drawColor.A /= 2;
                spriteBatch.Draw(texture, drawPosition - Main.screenPosition, frame, drawColor, drawRotation - MathHelper.PiOver2, frame.Size() / 2f, scale, SpriteEffects.None, 0);
            }
            for (int i = 0; i < 20f; i++)
            {
                Rectangle frame = texture.Frame(1, 5, 0, (frameY + i) % 5);
                float drawRotation = 0f - rotation + MathHelper.Pi / 10f * i;
                drawRotation *= 2f;
                Vector2 drawPosition = baseOffset.RotatedBy(drawRotation) + center;
                Color drawColor = Color.Lerp(Lighting.GetColor(drawPosition.ToTileCoordinates()), Color.White, 0.75f);
                drawColor.A /= 2;
                spriteBatch.Draw(texture, drawPosition - Main.screenPosition, frame, drawColor, drawRotation + MathHelper.PiOver2, frame.Size() / 2f, scale, SpriteEffects.None, 0);
            }
        }
    }
}
