using AAModClassic.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial_GiantCarrot : ModProjectile
    {
        public override string Texture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit_Carrot";

        private Vector2 drawOffset = Vector2.Zero;

        private ref float Time => ref Projectile.ai[2];
        private float Speed = 0f;
        private float Ground = 0f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 360;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 90;
            Projectile.hide = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Vector2 ground = CollisionUtils.FindSurfaceBelow(Projectile.Center.ToTileCoordinates(), true).ToWorldCoordinates();
            Ground = ground.Y + 16f;
            Projectile.Center = ground + new Vector2(0, Projectile.height * 0.4375f);
            Speed = Projectile.velocity.Y;
            Projectile.velocity.Y = 0f;
            Projectile.timeLeft += (int)Projectile.ai[0];
            Projectile.netUpdate = true;
        }

        public override void AI()
        {
            if(Projectile.Top.Y > Ground)
            {
                Projectile.active = false;
                return;
            }

            if (Time < Projectile.ai[0])
            {
                float lerp = MathHelper.Clamp(Time / (Projectile.ai[0] / 2f), 0f, 1f);
                float yOffset = MathHelper.Lerp(Projectile.height * 0.15f, 0f, lerp);
                drawOffset = Vector2.UnitY * yOffset + Main.rand.NextVector2Circular(8, 8);
            }
            else if (Time == Projectile.ai[0])
            {
                drawOffset = Vector2.Zero;
                Projectile.velocity.Y = Speed;
                Projectile.hostile = true;
            }
            else
            {
                if(Projectile.velocity.Y < -Speed * 0.75f)
                    Projectile.velocity.Y += Projectile.ai[1];
            }

            Time++;
        }

        public override bool? CanHitNPC(NPC target) => target.CountsAsACritter ? false : null;

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Color light = Lighting.GetColor(Projectile.Top.ToTileCoordinates());

            Rectangle frame = tex.Frame();
            float bottomY = Projectile.Bottom.Y + drawOffset.Y;
            int diff = (int)(bottomY - Ground);

            Vector2 scale = new(Projectile.width / tex.Width * 1.75f, Projectile.height / tex.Height * 1.25f);

            if (diff > 0)
                frame.Height -= (int)(diff / scale.Y);

            frame.Height -= 1;

            if (frame.Height <= 0)
                return false;

            Main.EntitySpriteDraw(tex, Projectile.Center + drawOffset - Main.screenPosition, frame, light, Projectile.rotation, tex.Size() * 0.5f, scale, 0, 0);
            return false;
        }
    }
}
