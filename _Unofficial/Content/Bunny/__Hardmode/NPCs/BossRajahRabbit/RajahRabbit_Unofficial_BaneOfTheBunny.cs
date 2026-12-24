using AAModClassic._Content.Bunny.__Hardmode.Items._BossRajahRabbit.Weapons;
using AAModClassic.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial_BaneOfTheBunny : ModProjectile
    {
        public override string Texture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit_BaneOfTheBunny";
        private const float TipDistance = 50f;
        private const float EmbedDepth = 12f;
        private const float SweepStep = 4f;
        private float HeadingAngle => Projectile.rotation - MathHelper.PiOver2;
        private Vector2 Heading => HeadingAngle.ToRotationVector2();
        private Vector2 Tip => Projectile.Center + Heading * TipDistance;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 420;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;
        }

        private int Time = 0;
        private Player impaleTarget = null;
        private int initialTargetDir = 0;
        private Vector2 impaleOffset = Vector2.Zero;
        private float impaleRotation = 0f;
        private bool haveImpaled = false;
        private bool stuckInTile = false;

        public override void AI()
        {
            if (haveImpaled)
            {
                if (impaleTarget != null)
                {
                    if (impaleTarget.active && !impaleTarget.dead)
                    {
                        impaleTarget.AddBuff(BuffID.Bleeding, 2);

                        float flip = impaleTarget.direction != initialTargetDir ? -1f : 1f;
                        Vector2 impalePos = impaleTarget.MountedCenter + new Vector2(impaleOffset.X * flip, impaleOffset.Y);
                        Projectile.Center = impaleTarget.RotatedRelativePoint(impalePos, addGfxOffY: true);

                        Vector2 impaleDir = impaleRotation.ToRotationVector2();
                        Projectile.rotation = new Vector2(impaleDir.X * flip, impaleDir.Y).ToRotation() + impaleTarget.fullRotation + MathHelper.PiOver2;
                    }
                    else
                    {
                        impaleTarget = null;
                        Projectile.velocity = Heading * Main.rand.NextFloat(1f, 2f);
                    }
                }
                else
                {
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    Projectile.velocity.Y -= 0.03f;
                }
            }
            else if (stuckInTile)
            {
                if (!SolidAt(Tip))
                    Projectile.Kill();

                if(!Main.dedServ && Projectile.timeLeft > 60)
                {
                    Player player = Main.LocalPlayer;
                    Point tileCoords = Projectile.Center.ToTileCoordinates();

                    if (Projectile.Hitbox.Contains(Main.MouseWorld.ToPoint()) && player.IsInTileInteractionRange(tileCoords.X, tileCoords.Y, TileReachCheckSettings.Simple))
                    {
                        player.noThrow = 2;
                        player.cursorItemIconEnabled = true;
                        player.cursorItemIconID = ModContent.ItemType<BaneOfTheBunny>();

                        if (player.heldProj == -1 && !player.ItemAnimationActive && !player.CCed && Main.mouseRight && Main.mouseRightRelease)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<RajahRabbit_Unofficial_BaneOfTheBunny_Stolen>(), 1000, 1f, Main.myPlayer);
                            Projectile.Kill();
                        }
                    }
                }
            }
            else
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                if (!SolidAt(Tip) && SweepTip(out Vector2 safeTip, out Point hitTile))// && ShouldStick())
                {
                    StickInTile(safeTip, hitTile);
                    if (Projectile.ai[0] == 0)
                    {
                        for (int i = -3; i <= 3; i++)
                        {
                            if (i == 0)
                                continue;
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Vector2.UnitX * 96 * i, Vector2.UnitY * -24f, ModContent.ProjectileType<RajahRabbit_Unofficial_GiantCarrot>(), 40, 1f, -1, 16 + MathF.Abs(8 * i), 1.6f);
                        }
                    }
                    else
                        Projectile.timeLeft = 60;
                }
            }

            if (Projectile.timeLeft <= 60)
            {
                Projectile.Opacity = Projectile.timeLeft / 60f;
                Projectile.hostile = false;
            }

            Time++;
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
            Projectile.hostile = false;
            Projectile.timeLeft = 240;
            stuckInTile = true;

            if (!Main.dedServ)
                WorldGen.KillTile(hitTile.X, hitTile.Y, effectOnly: true);
        }

        public override bool CanHitPlayer(Player target) => !haveImpaled;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (stuckInTile)
            {
                target.AddBuff(BuffID.Bleeding, 60);
                return;
            }

            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = 240;
            impaleTarget = target;
            initialTargetDir = target.direction;
            Vector2 hitPos = target.RotatedRelativePoint(Projectile.Center, reverseRotation: true, addGfxOffY: true);
            impaleOffset = hitPos - target.MountedCenter;
            impaleRotation = HeadingAngle - target.fullRotation;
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

            Main.EntitySpriteDraw(tex, drawPosition, frame, Color.White * Projectile.Opacity, Projectile.rotation, frame.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            return false;
        }

        public override void DrawBehind(int index, List<int> drawCacheProjsBehindNPCsAndTiles, List<int> drawCacheProjsBehindNPCs, List<int> drawCacheProjsBehindProjectiles, List<int> drawCacheProjsOverWiresUI, List<int> overWiresUI)
        {
            if (Time >= 30)
            {
                Projectile.hide = true;
                drawCacheProjsBehindNPCsAndTiles.Add(index);
            }
            else
                Projectile.hide = false;
        }
    }
}