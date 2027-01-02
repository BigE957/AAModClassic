using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Items;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Tiles;
using AAModClassic.Music;
using Microsoft.Xna.Framework;
using System;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny
{
    public class BunnySanctuaryBiome : ModBiome
    {
        public override bool IsBiomeActive(Player player)
        {
            foreach (TileEntity entity in TileEntity.ByPosition.Values)
            {
                if (entity is not SanctuaryHeart_TileEntity heartTE || !heartTE.IsSanctuaryActive)
                    continue;

                if (heartTE.Center.Distance(player.Center) <= heartTE.Radius)
                    return true;
            }
            return false;
        }

        public override int Music => MusicManagementSystem.MusicSlots["BunnySanctuary"];

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
    }

    public class BunnySanctuaryGlobalNPC : GlobalNPC
    {
        private const float MoveToSanctuaryRange = 1200f;
        public override void PostAI(NPC npc)
        {
            if (!npc.CountsAsACritter)
                return;

            SanctuaryHeart_TileEntity heartTE = null;
            float best = MoveToSanctuaryRange;

            foreach (TileEntity entity in TileEntity.ByPosition.Values)
            {
                if (entity is SanctuaryHeart_TileEntity { IsSanctuaryActive: true } te
                    && npc.Distance(te.Center) < best)
                {
                    best = npc.Distance(te.Center);
                    heartTE = te;
                }
            }

            if (heartTE == null || npc.aiStyle != NPCAIStyleID.Passive || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            npc.homeTileX = heartTE.Position.X + 1;
            npc.homeTileY = heartTE.Position.Y + 4;

            float offset = heartTE.Center.X - npc.Center.X;
            float distanceX = MathF.Abs(offset);
            float limit = heartTE.Radius * 0.85f;

            if (distanceX <= limit || npc.ai[0] > 1f)
                return;

            int toward = Math.Sign(offset);

            if (npc.ai[0] == 1f && npc.direction == toward && npc.ai[1] >= 60f)
                return;

            if (Main.rand.NextBool(30))
            {
                npc.direction = toward;
                npc.ai[0] = 1f;
                npc.ai[1] = Main.rand.Next(150, 450);
                npc.netUpdate = true;
            }
        }

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item)
        {
            if (npc.CountsAsACritter && npc.HasBuff(BuffID.DryadsWard))
                return false;

            return null;
        }

        public override bool CanBeHitByNPC(NPC npc, NPC attacker)
        {
            if (npc.CountsAsACritter && npc.HasBuff(BuffID.DryadsWard))
                return false;

            return true;
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (npc.CountsAsACritter && npc.HasBuff(BuffID.DryadsWard))
                return false;

            return null;
        }
    }
}
