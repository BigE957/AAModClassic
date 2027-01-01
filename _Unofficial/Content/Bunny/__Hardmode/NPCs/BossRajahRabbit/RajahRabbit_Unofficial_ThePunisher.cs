using AAModClassic._Content.Bunny.__Hardmode.Items._BossRajahRabbit.Weapons;
using AAModClassic.Utilities;
using AAModClassic.Utilities.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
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
        private Vector2 GetHoldPosition() => (Holder.ModNPC as RajahRabbit_Unofficial).GetHandPosition();

        public ref float SwingTime => ref Projectile.ai[1];
        public ref float Time => ref Projectile.ai[2];

        internal enum PunisherState
        {
            Hanging,
            Spinning,
            OverheadSwing,
            SwingAtPlayer,
            Launching,
            ReelBack,
        }
        internal PunisherState MyState = PunisherState.Hanging;//{ get => (PunisherState)Projectile.ai[2]; set => Projectile.ai[2] = (float)value; }
        
        private VerletObject FlailChain = null;
        private float spinCounter = 0;
        private float previousAngle = 0f;
        private Vector2 olderPosition = Vector2.Zero;
        private bool launchAtPlayer = false;
        private float launchAngle = 0;
        private float launchSpeed = 0f;
        private int spinDirection = 1;

        private enum PunisherType
        {
            Grounded,
            Aerial,
        }
        private PunisherType Behavior => (Holder.ModNPC as RajahRabbit_Unofficial).MyState == RajahRabbit_Unofficial.UnofficialRajahState.Grounded ? PunisherType.Grounded : PunisherType.Aerial;

        public override void OnSpawn(IEntitySource source)
        {
            FlailChain = VerletIntegration.CreateVerletChain(Projectile.Center, Projectile.Center, ChainSegments, 12f);
        }

        public override bool PreAI()
        {
            if(!Holder.active || Holder.ModNPC is not RajahRabbit_Unofficial)
            {
                Projectile.active = false;
                return false;
            }
            return true;
        }

        public override void AI()
        {
            Projectile.timeLeft = 100;
            float gravity = 0.3f;
            float rotationStrength = 0f;
            float spinSpeed = 1.25f * spinDirection;
            float angle;

            switch (MyState)
            {
                case PunisherState.Hanging:
                    angle = UpdateVerlet(gravity, 0f, 0f);
                    if (Time > 60)
                    {
                        spinDirection = Holder.Center.X < Main.LocalPlayer.Center.X ? 1 : -1;
                        MyState = PunisherState.Spinning;
                        Time = 0;
                        previousAngle = angle;
                        olderPosition = Projectile.oldPosition;
                        return;
                    }
                    break;
                case PunisherState.Spinning:
                    float lerp = MathHelper.Clamp(Time / 30f, 0f, 1f);
                    rotationStrength = MathHelper.Lerp(0f, 1f, MathUtils.SineInEasing(lerp));
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);

                    if(Behavior == PunisherType.Aerial && Time >= 30f && Time < (SwingTime - 30) && Time % 4 == 0)
                    {
                        int type = ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>();
                        Vector2 dir = Projectile.rotation.ToRotationVector2();
                        if(MathF.Sign(spinSpeed) == -1)
                            dir = dir.RotatedBy(-MathHelper.Pi);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, dir * 12f, type, Projectile.damage, Projectile.knockBack, -1, 0f, 0.01f * MathF.Sign(spinSpeed));
                    }

                    if (Time > SwingTime)
                    {
                        MyState = Behavior == PunisherType.Aerial ? PunisherState.SwingAtPlayer : PunisherState.OverheadSwing;
                        Time = 0;
                        previousAngle = angle;
                        olderPosition = Projectile.oldPosition;
                        return;
                    }
                    break;
                case PunisherState.OverheadSwing:
                    rotationStrength = 1f;
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);
                    Vector2 displacement = Projectile.position - Projectile.oldPosition; //angle.ToRotationVector2() - previousAngle.ToRotationVector2();

                    if (displacement.Y > 0 && MathF.Sign(displacement.X) == MathF.Sign(spinSpeed))
                    {
                        MyState = PunisherState.Launching;
                        launchAtPlayer = false;
                        Time = 0;
                        previousAngle = angle;
                        olderPosition = Projectile.oldPosition;
                        return;
                    }
                    break;
                case PunisherState.SwingAtPlayer:
                    rotationStrength = 1f;
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);

                    displacement = Projectile.position - Projectile.oldPosition;
                    Vector2 previousDisplacement = Projectile.oldPosition - olderPosition;
                    Vector2 goalDirection = Projectile.Center.DirectionTo(Main.LocalPlayer.Center);
                    Vector2 currentDir = displacement.SafeNormalize(Vector2.Zero);
                    Vector2 previousDir = previousDisplacement.SafeNormalize(Vector2.Zero);

                    bool hasValidHistory = displacement.LengthSquared() > 0.001f && previousDisplacement.LengthSquared() > 0.001f;
                    float currentAlign = Vector2.Dot(currentDir, goalDirection);
                    float previousAlign = Vector2.Dot(previousDir, goalDirection);

                    bool shouldLaunch = hasValidHistory && ((currentAlign > 0.92f && currentAlign < previousAlign) || currentAlign > 0.985f);

                    if (shouldLaunch)
                    {
                        MyState = PunisherState.Launching;
                        launchAtPlayer = true;
                        Time = 0;
                        previousAngle = angle;
                        olderPosition = Projectile.oldPosition;
                        return;
                    }
                    break;
                case PunisherState.Launching:
                    if (Time == 0)
                    {
                        Vector2 dir;
                        int extraSegmentsNeeded; 

                        if (launchAtPlayer)
                        {
                            dir = Projectile.Center.DirectionTo(Main.LocalPlayer.Center);
                            if(MathF.Sign(dir.X) == MathF.Sign(spinSpeed))
                                dir = dir.RotatedBy(0.1f * -MathF.Sign(dir.X));
                            launchAngle = dir.ToRotation();
                            if (!MathUtils.TryGetLaunchSpeed(Projectile.Center, Main.LocalPlayer.Center, dir, 0.6f, out launchSpeed))
                            {
                                //Epic fail, can probably make rajah do smth else
                                launchSpeed = 30f;
                                //Main.NewText("Epic Fail");
                            }
                            else
                                launchSpeed = MathF.Max(launchSpeed, 30f);

                            //Main.NewText(launchSpeed);

                            float straightLineDistance = GetHoldPosition().Distance(Main.LocalPlayer.Center);
                            extraSegmentsNeeded = (int)MathF.Ceiling(straightLineDistance / 12f) - FlailChain.Count + 1;
                        }
                        else
                        {
                            VerletPoint tip = FlailChain.Points[^1];
                            Vector2 tipVelocity = tip.Position - tip.OldPosition;
                            dir = tipVelocity.SafeNormalize(Vector2.UnitY);
                            launchSpeed = 20f;
                            extraSegmentsNeeded = 6;
                        }

                        FlailChain.Points[0].Locked = false;
                        for (int i = 0; i < extraSegmentsNeeded; i++)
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

                    if (launchAtPlayer && Time < 10)
                    {
                        Projectile.velocity = launchAngle.ToRotationVector2() * launchSpeed;
                        Projectile.rotation = launchAngle;
                        FlailChain[^1].Position = FlailChain[^1].OldPosition;
                        FlailChain[^1].Position += Projectile.velocity;
                    }

                    if(launchAtPlayer && (FlailChain.Count * 12f) - Projectile.Distance(GetHoldPosition()) < 0f)
                    {
                        MyState = PunisherState.ReelBack;
                        Time = 0;
                        previousAngle = angle;
                        olderPosition = Projectile.oldPosition;
                        return;
                    }

                    if (!Projectile.tileCollide && Projectile.velocity.Y > 0)
                        Projectile.tileCollide = true;
                    break;

                case PunisherState.ReelBack:
                    {
                        Projectile.tileCollide = false; // we clip against tiles ourselves below

                        Vector2 hold = GetHoldPosition();
                        float toHold = Projectile.Center.Distance(hold);
                        if (toHold < 24f || Time > 120)
                        {
                            Projectile.active = false;
                            return;
                        }

                        float speed = MathF.Min(8f + (2f * Time), 24f);
                        Vector2 wanted = Projectile.Center.DirectionTo(hold) * MathF.Min(speed, toHold);
                        Vector2 step = Collision.TileCollision(Projectile.position, wanted, Projectile.width, Projectile.height);

                        VerletPoint reelTip = FlailChain[^1];
                        reelTip.Locked = true;
                        reelTip.Position = Projectile.Center + step;

                        ReelInChain(MathF.Min(GetChainLength() - reelTip.Position.Distance(hold), 60f));

                        angle = UpdateVerlet(gravity, 0f, 0f, loops: 40);
                        break;
                    }

                default:
                    angle = UpdateVerlet(gravity, spinSpeed, rotationStrength);
                    break;
            }

            
            //foreach (var p in FlailChain.Positions)
            //    Dust.QuickDust(p, Color.Red);

            Time++;
            previousAngle = angle;
            olderPosition = Projectile.oldPosition;
        }

        private float UpdateVerlet(float gravity, float spinSpeed, float rotationStrength, int loops = 10)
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
            VerletIntegration.VerletSimulation(FlailChain, loops, gravity, false);

            Projectile.velocity = FlailChain[^1].Position - Projectile.Center;
            Projectile.rotation = FlailChain[^2].Position.AngleTo(FlailChain[^1].Position) + MathHelper.PiOver2;
            return angle;
        }

        private float GetChainLength()
        {
            float total = 0f;
            foreach (VerletPoint p in FlailChain.Points)
                foreach (var link in p.Connections)
                    if (link.Length > 0f)
                        total += link.Length;
            return total;
        }

        private void ReelInChain(float amount)
        {
            var points = FlailChain.Points;
            while (amount > 0f && points.Count > 2)
            {
                VerletPoint first = points[0];
                int i = first.Connections.FindIndex(c => c.Length != -1);
                float length = first.Connections[i].Length;

                if (length > amount)
                {
                    first.Connections[i] = (first.Connections[i].Point, length - amount);
                    return;
                }

                amount -= length;
                points.RemoveAt(0);
                points[0].Locked = true;
            }
        }

        public override bool? CanHitNPC(NPC target) => target.CountsAsACritter ? false : null;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (MyState == PunisherState.Launching)
            {
                MyState = PunisherState.ReelBack;
                Time = 0;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (MyState == PunisherState.Launching)
            {
                if(!launchAtPlayer)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        float lerp = MathHelper.Clamp(i / 9f, 0f, 1f);
                        float curve = MathUtils.SineOutEasing(lerp);
                        float yVelo = MathHelper.Lerp(-6f, -18f, curve);
                        
                        Vector2 projVelocity = new(spinDirection * (2 + (0.9f * i)), yVelo);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Top, projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0.2f);
                        
                        projVelocity = new(spinDirection * (4 + (0.9f * i)), yVelo);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Top, projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0.2f);
                    }

                    for(int i = 0; i < 15; i++)
                    {
                        Vector2 offset = Vector2.UnitX * (64 + (96 * i)) * spinDirection;
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Top + offset, Vector2.UnitY * -10f, ModContent.ProjectileType<RajahRabbit_Unofficial_GiantCarrot>(), 40, 1f, -1, 20 + MathF.Abs(6 * i), 0.5f);
                    }
                }
                MyState = PunisherState.ReelBack;
                Time = 0;
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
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
