using AAModClassic.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial_BaneOfTheBunny_Stolen : ModProjectile
    {
        public override string Texture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit_BaneOfTheBunny";
        public static int ImpaleTime => 540;
        private const float TipDistance = 50f;
        private const float EmbedDepth = 12f;
        private const float SweepStep = 4f;
        private float HeadingAngle => Projectile.rotation - MathHelper.PiOver2;
        private Vector2 Heading => HeadingAngle.ToRotationVector2();
        private Vector2 Tip => Projectile.Center + Heading * TipDistance;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 420;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;
        }

        private BotBState myState = BotBState.Holding;
        private Player Owner => Main.player[Projectile.owner];
        private NPC impaleTarget = null;
        private int initialTargetDir = 0;
        private Vector2 impaleOffset = Vector2.Zero;
        private float impaleRotation = 0f;
        private bool haveImpaled = false;
        private bool stuckInTile = false;

        public override void AI()
        {
            switch(myState)
            {
                case BotBState.Holding:
                    Projectile.velocity = Vector2.Zero;

                    Owner.heldProj = Projectile.whoAmI;
                    Owner.GetModPlayer<StolenBaneOfTheBunnyPlayer>().holdingBaneOfTheBunny = true;

                    float armAngle = Owner.MountedCenter.AngleTo(Projectile.Center) - MathHelper.PiOver2;
                    Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armAngle);

                    if (Main.myPlayer == Projectile.owner)
                    {
                        Owner.ChangeDir(Main.MouseWorld.X >= Owner.MountedCenter.X ? 1 : -1);
                        
                        float aimAngle = Owner.MountedCenter.AngleTo(Main.MouseWorld);
                        Vector2 holdOffset = new Vector2(0f, -14f * Owner.direction).RotatedBy(aimAngle);

                        Projectile.Center = Owner.MountedCenter + holdOffset;
                        Projectile.rotation = aimAngle + MathHelper.PiOver2;

                        if (Main.mouseLeft && Main.mouseLeftRelease)
                        {
                            Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * 32f;
                            Projectile.friendly = true;
                            Projectile.tileCollide = true;
                            myState = BotBState.Thrown;
                            Projectile.netUpdate = true;
                            Owner.heldProj = -1;
                        }
                    }

                    Projectile.timeLeft = 240;
                    break;

                case BotBState.Thrown:
                    Projectile.friendly = true;
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                    if (!SolidAt(Tip) && SweepTip(out Vector2 safeTip, out Point hitTile))
                        StickInTile(safeTip, hitTile);
                    break;
                
                case BotBState.ImpaledInGround:
                    //if (!SolidAt(Tip))
                    //    Projectile.Kill();
                    break;

                case BotBState.ImpaledInTarget:
                    if (impaleTarget != null && impaleTarget.active && impaleTarget.life > 0)
                    {
                        impaleTarget.AddBuff(BuffID.Bleeding, 2);

                        float flip = impaleTarget.direction != initialTargetDir ? -1f : 1f;
                        Vector2 flippedOffset = new(impaleOffset.X * flip, impaleOffset.Y);

                        Projectile.Center = impaleTarget.Center + flippedOffset.RotatedBy(impaleTarget.rotation) + new Vector2(0f, impaleTarget.gfxOffY);
                        if (impaleTarget.ModNPC is RajahRabbit_Unofficial rajah)
                            Projectile.position.Y += rajah.DrawData.TorsoYOffset;

                        Vector2 impaleDir = impaleRotation.ToRotationVector2();
                        Projectile.rotation = new Vector2(impaleDir.X * flip, impaleDir.Y).ToRotation() + impaleTarget.rotation + MathHelper.PiOver2;
                    }
                    else
                    {
                        impaleTarget = null;
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                        Projectile.velocity.Y += 0.03f;
                    }
                    break;
            }

            if (Projectile.timeLeft <= 60)
                Projectile.Opacity = Projectile.timeLeft / 60f;
        }

        private static bool SolidAt(Vector2 worldPos) => Collision.SolidCollision(worldPos - new Vector2(1f), 2, 2);

        private bool SweepTip(out Vector2 safeTip, out Point hitTile)
        {
            Vector2 start = Tip;
            Vector2 move = Projectile.velocity;
            int steps = Math.Max(1, (int)MathF.Ceiling(move.Length() / SweepStep));

            safeTip = start;
            hitTile = default;

            for (int i = 1; i <= steps; i++)
            {
                Vector2 p = start + move * (i / (float)steps);
                if (SolidAt(p))
                {
                    Vector2 lo = safeTip, hi = p;
                    for (int k = 0; k < 4; k++)
                    {
                        Vector2 mid = (lo + hi) * 0.5f;
                        if (SolidAt(mid))
                            hi = mid;
                        else
                            lo = mid;
                    }
                    safeTip = lo;
                    hitTile = hi.ToTileCoordinates();
                    return true;
                }
                safeTip = p;
            }
            return false;
        }

        private void StickInTile(Vector2 safeTip, Point hitTile)
        {
            Vector2 heading = Heading;

            Projectile.Center = safeTip + heading * EmbedDepth - heading * TipDistance;
            Projectile.velocity = Vector2.Zero;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            stuckInTile = true;
            myState = BotBState.ImpaledInGround;

            if (!Main.dedServ)
                WorldGen.KillTile(hitTile.X, hitTile.Y, effectOnly: true);
        }

        public override bool? CanHitNPC(NPC target) => !haveImpaled && !stuckInTile ? null : false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (stuckInTile || haveImpaled)
                return;

            myState = BotBState.ImpaledInTarget;
            Projectile.Center += Projectile.velocity;
            Projectile.velocity = Vector2.Zero;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = ImpaleTime;

            impaleTarget = target;
            initialTargetDir = target.direction;
            if(impaleTarget.ModNPC is RajahRabbit_Unofficial rajah)
                Projectile.position.Y -= rajah.DrawData.TorsoYOffset;

            impaleOffset = (Projectile.Center - target.Center).RotatedBy(-target.rotation);
            impaleRotation = HeadingAngle - target.rotation;
            haveImpaled = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.Location.ToVector2(), new Vector2(targetHitbox.Width, targetHitbox.Height), Projectile.Center, Tip, 16f, ref collisionPoint);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.velocity.LengthSquared() > 0f && impaleTarget == null)
                DrawingUtils.DrawCenteredAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type], lightColor * Projectile.Opacity, 2);

            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;
            Rectangle frame = tex.Frame();

            Main.EntitySpriteDraw(tex, drawPosition, frame, lightColor * Projectile.Opacity, Projectile.rotation, frame.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            return false;
        }

        public override void DrawBehind(int index, List<int> drawCacheProjsBehindNPCsAndTiles, List<int> drawCacheProjsBehindNPCs, List<int> drawCacheProjsBehindProjectiles, List<int> drawCacheProjsOverWiresUI, List<int> overWiresUI)
        {
            switch(myState)
            {
                case BotBState.Holding:
                    Projectile.hide = false;
                    break;
                case BotBState.ImpaledInGround:
                    Projectile.hide = true;
                    drawCacheProjsBehindNPCsAndTiles.Add(index);
                    break;
                case BotBState.ImpaledInTarget:
                    Projectile.hide = true;
                    drawCacheProjsBehindNPCs.Add(index);
                    break;
            }
        }
    }

    public class StolenBaneOfTheBunnyPlayer : ModPlayer
    {
        public bool holdingBaneOfTheBunny = false;
        private bool waitForMouseRelease = false;

        public override void ResetEffects()
        {
            if (holdingBaneOfTheBunny)
                waitForMouseRelease = true;

            if (!holdingBaneOfTheBunny && waitForMouseRelease && Main.myPlayer == Player.whoAmI && !Main.mouseLeft)
                waitForMouseRelease = false;

            holdingBaneOfTheBunny = false;
        }

        public override bool CanUseItem(Item item) => !holdingBaneOfTheBunny && !waitForMouseRelease;
    }
}
