using AAModClassic._Content.Bunny.__Hardmode.Items._BossRajahRabbit.Weapons;
using AAModClassic.Utilities;
using AAModClassic.Utilities.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial_ThePunisher : ModProjectile
    {
        public override string Texture => ModContent.GetInstance<ThePunisher_Holdout>().Texture;
        public static Asset<Texture2D> Chain;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("The Punisher");

            Chain = ModContent.Request<Texture2D>(ModContent.GetInstance<ThePunisher_Holdout>().Texture + "_Chain");
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        private static int ChainSegments => 10;

        private NPC Holder => Main.npc[(int)Projectile.ai[0]];
        private ref float Time => ref Projectile.ai[1];
        private Vector2 GetHoldPosition() => (Holder.ModNPC as RajahRabbit_Unofficial).GetHandPosition();
        private VerletObject FlailChain = null;
        private float spinCounter = 0;
        private float overheadCounter = 0;
        private float previousAngle = 0f;
        //private bool tileHit = true;

        private enum PunisherState
        {
            Hanging,
            Spinning,
            OverheadSwing,
            SwingAtPlayer,
            Launching,
        }
        private PunisherState MyState { get => (PunisherState)Projectile.ai[2]; set => Projectile.ai[2] = (float)value; }

        public override void OnSpawn(IEntitySource source)
        {
            FlailChain = VerletIntegration.CreateVerletChain(Projectile.Center, Projectile.Center, ChainSegments, 12f);
        }

        public override void AI()
        {
            Projectile.timeLeft = 100;
            float gravity = 0.3f;
            float rotationStrength = 0f;
            float spinSpeed = 0f;
            float angle;

            switch (MyState)
            {
                case PunisherState.Hanging:
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);
                    if (Time > 60)
                    {
                        MyState = PunisherState.Spinning;
                        Time = 0;
                        previousAngle = angle;
                        return;
                    }
                    break;
                case PunisherState.Spinning:
                    float lerp = MathHelper.Clamp(Time / 30f, 0f, 1f);
                    spinSpeed = 1.25f;
                    rotationStrength = MathHelper.Lerp(0f, 1f, MathUtils.SineInEasing(lerp));
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);

                    if (Time > 240)
                    {
                        MyState = PunisherState.OverheadSwing;
                        Time = 0;
                        previousAngle = angle;
                        return;
                    }
                    break;
                case PunisherState.OverheadSwing:
                    spinSpeed = 1.25f;
                    rotationStrength = 1f;
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);
                    Vector2 displacement = angle.ToRotationVector2() - previousAngle.ToRotationVector2();

                    if (displacement.Y > 0 && MathF.Sign(displacement.X) == MathF.Sign(spinSpeed))
                    {
                        MyState = PunisherState.Launching;
                        Time = 0;
                        previousAngle = angle;
                        return;
                    }
                    break;
                //case PunisherState.SwingAtPlayer:
                //    break;
                case PunisherState.Launching:
                    if (Time == 0)
                    {
                        VerletPoint tip = FlailChain.Points[^1];
                        Vector2 tipVelocity = tip.Position - tip.OldPosition;
                        Vector2 dir = tipVelocity.SafeNormalize(Vector2.UnitY);
                        float launchSpeed = 15f;

                        FlailChain.Points[0].Locked = false;
                        for (int i = 0; i < 15; i++)
                        {
                            VerletPoint p = new(FlailChain.Positions[0], false);
                            VerletIntegration.ConnectVerlets(p, FlailChain.Points[0], 12f);
                            FlailChain.Points.Insert(0, p);
                        }
                        FlailChain.Points[0].Locked = true;

                        foreach (VerletPoint p in FlailChain.Points)
                            p.OldPosition = p.Position - dir * launchSpeed;
                    }

                    angle = UpdateVerlet(0.6f, 0f, 0f);
                    Projectile.tileCollide = true;
                    break;

                default:
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);
                    break;
            }

            
            //foreach (var p in FlailChain.Positions)
            //    Dust.QuickDust(p, Color.Red);

            Time++;
            previousAngle = angle;
        }

        private float UpdateVerlet(float gravity, float spinSpeed, float rotationStrength)
        {
            spinCounter += spinSpeed;
            float angle = spinCounter / MathHelper.TwoPi;

            Vector2 rotation = Vector2.UnitX.RotatedBy(angle) * rotationStrength;
            FlailChain[0].Position = GetHoldPosition();
            if (rotationStrength != 0)
            {
                FlailChain[1].Position += rotation * 8f;
                FlailChain[2].Position += rotation * 24f;
            }
            VerletIntegration.VerletSimulation(FlailChain, gravity: gravity, windAffected: false);
            if (FlailChain[^1].Locked)
                FlailChain[^1].Position = Projectile.Center;
            else
            {
                Projectile.velocity = FlailChain[^1].Position - Projectile.Center;
                Projectile.rotation = FlailChain[^2].Position.AngleTo(FlailChain[^1].Position) + MathHelper.PiOver2;
            }
            return angle;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.Center += oldVelocity;
            Projectile.velocity = Vector2.Zero;
            FlailChain[^1].Position = Projectile.Center;
            FlailChain[^1].Locked = true;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            /*
            BezierCurve curve = new(GetHoldPosition(), (GetHoldPosition() + Projectile.Center) / 2f, Projectile.Center);

            for(int i = 0; i < ChainSegments; i++)
            {
                float ratio = i / (float)ChainSegments;
                Vector2 start = curve.Evaluate(ratio);

                float next = (i + 1) / (float)ChainSegments;
                Vector2 end = curve.Evaluate(next);

                Vector2 middle = (start + end) / 2f;
                Color light = Lighting.GetColor(middle.ToTileCoordinates());

                Main.EntitySpriteDraw(Chain.Value, start - Main.screenPosition, null, light, start.AngleTo(end) + MathHelper.PiOver2, new Vector2(Chain.Width() / 2f, 2), new Vector2(1f, start.Distance(end) / (Chain.Height() - 2)), 0, 0);
            }
            */

            for (int i = 0; i < FlailChain.Count - 1; i++)
            {
                Vector2 start = FlailChain.Positions[i];
                Vector2 end = FlailChain.Positions[i + 1];
                Vector2 dir = start.DirectionTo(end);

                Rectangle frame = Chain.Frame(1, 2, 0, i % 2);

                float stretch = Vector2.Distance(start, end) / frame.Height;
                stretch += 0.1f;

                Main.EntitySpriteDraw(Chain.Value, start - Main.screenPosition, frame, Lighting.GetColor(((start + end) / 2f).ToTileCoordinates()), dir.ToRotation() - MathHelper.PiOver2, new Vector2(frame.Width / 2f, 2f), new Vector2(1, stretch), 0, 0);
            }

            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() * 0.5f, Projectile.scale, 0, 0);
            return false;
        }
    }
}
