using AAModClassic._Content.Bunny.__Hardmode.NPCs.__BossRajahRabbit;
using AAModClassic._CrossMod.Fables;
using AAModClassic._Unofficial.Content.Bunny.RajahRendering;
using AAModClassic.Effects;
using AAModClassic.Music;
using AAModClassic.Particles;
using AAModClassic.Particles.Types;
using AAModClassic.Utilities;
using AAModClassic.Utilities.AbstractsLikeDigitalCircus.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    [AutoloadBossHead]
    public class RajahRabbit_Unofficial : ModNPC, IDrawRajah
    {
        public override string Texture => "AAModClassic/_Unofficial/Content/Bunny/RajahRendering/RajahRabbit_Unofficial_Torso";
        public override string BossHeadTexture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit_Head_Boss";

        public override void SetStaticDefaults()
        {
            this.HideFromBestiary();
        }

        public enum UnofficialRajahState
        {
            Spawn,
            Grounded,
            Flying,
            Test
        }
        public UnofficialRajahState MyState { get => (UnofficialRajahState)NPC.ai[3]; set => NPC.ai[3] = (float)value; }
        public ref float Time => ref NPC.ai[2];
        public bool AttackFlag = false;
        public int AttackCounter = 0;
        public int SubAttackCounter = 0;
        public float AttackValue = 0f;
        public int TargetGroundedCounter = 0;
        public enum UnofficialRajahSubState
        {
            //Grounded
            Jump_Over,
            Jump_Targeted,
            Jump_Spam,

            Mace_Slam,
            Spear_Jump,
            GroundSpikes,

            Wounded,

            //Aerial
            Aerial_Idle,
            CarrotBarrage,
            DiveBomb,
            Spear_Throw,
            Mace_Spin
        }
        public UnofficialRajahSubState subState = UnofficialRajahSubState.Spear_Jump;
        private int Exhaustion = 0;
        private int ExhaustionCap => MyState == UnofficialRajahState.Flying ? 6 : int.MaxValue;

        private RajahDrawData drawData = new() { AnimationDuration = 60 };
        public ref RajahDrawData DrawData => ref drawData;
        private float IdealRotation = 0f;

        public override void SetDefaults()
        {
            NPC.width = 100;
            NPC.height = 160;
            NPC.aiStyle = -1;
            NPC.damage = 130;
            NPC.defense = 90;
            NPC.lifeMax = 65000;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 1000f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = new SoundStyle("AAModClassic/Sounds/Rajah");
            NPC.value = Item.buyPrice(0, 1, 10, 0);
            NPC.boss = true;
            NPC.netAlways = true;
            Music = MusicManagementSystem.MusicSlots["Silence"];
        }

        public override void AI()
        {
            NPC.noTileCollide = drawData.Flying = MyState == UnofficialRajahState.Flying;
            NPC.damage = MyState == UnofficialRajahState.Flying ? 0 : NPC.defDamage;

            //Dust.QuickDust(GetHandPosition(true), Color.Red);
            //Dust.QuickDust(GetHandPosition(false), Color.Green);

            switch (MyState)
            {
                case UnofficialRajahState.Spawn:
                    NPC.spriteDirection = NPC.direction = -1;
                    drawData.AngledPerspective = false;

                    if (Time < 180)
                    {
                        drawData.Play<RajahAnimation_Seethe>();

                        float moveLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 60f, 0f, 1f));
                        float effectLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 120f, 0f, 1f));
                        VignetteSystem.SetVignette(effectLerp, NPC.Center);
                        CameraSystem.InterpolateCamera(NPC.Center, moveLerp);
                        CameraSystem.Zoom = effectLerp * 1.5f;

                        if (Time == 0)
                            CameraSystem.StartRampingScreenShake(NPC.Center, Vector2.UnitX, 0.75f, 1.25f, 6f, 270);

                        if (Time == 160)
                            Roar();
                    }
                    else if (Time == 180)
                    {
                        CalamityFables.DisplayBossIntroCard("RajahRabbit", 120, false, Color.Red, Color.Gold, Color.Green, Color.Green);
                        ChatUtils.Chat(NPC.TypeName + " " + Language.GetTextValue("Mods.AAModClassic.Common.BosshasAwoken"), new Color(175, 75, 255));
                        CameraSystem.StartScreenShake(NPC.Center, Vector2.UnitX, 8f, 12f, 150);

                        VignetteSystem.SetVignette(1f, NPC.Center);
                        CameraSystem.CameraCenter = NPC.Center;
                        CameraSystem.Zoom = 1f;

                        BossRoar pulse = new(NPC.Center, Color.Black, Main.rand.NextFloatDirection(), 0.1f, 3f, 30);
                        ParticleSystem.SpawnParticle(pulse);
                    }
                    else if (Time < 330)
                    {
                        CameraSystem.CameraCenter = NPC.Center;

                        float effectLerp = MathUtils.PolyOutEasing(1f - MathHelper.Clamp((Time - 180) / 18f, 0f, 1f), 1.5f);

                        VignetteSystem.SetVignette(effectLerp, NPC.Center);
                        CameraSystem.Zoom = effectLerp;

                        if (Time % 15 == 0)
                        {
                            BossRoar pulse = new(NPC.Center, Color.Black, Main.rand.NextFloatDirection(), 0.1f, 3f, 30);
                            ParticleSystem.SpawnParticle(pulse);
                        }
                    }
                    else
                    {
                        MyState = UnofficialRajahState.Grounded; //Test;
                        subState = UnofficialRajahSubState.Jump_Targeted;
                        drawData.Play<RajahAnimation_Idle>();
                        Time = -120;
                        Music = MusicManagementSystem.MusicSlots["Rajah"];
                        //NPC.Transform(ModContent.NPCType<RajahRabbit>());
                        return;
                    }
                    break;
                case UnofficialRajahState.Grounded:
                    Vector2 goal;
                    bool jumpLanded;

                    switch (subState)
                    {
                        case UnofficialRajahSubState.Jump_Targeted:
                            goal = Main.LocalPlayer.Center + Vector2.UnitX * MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X) * 48f;
                            JumpBehavior(goal, 0.6f, 18f, (int)Time, true, out jumpLanded);

                            if (!AttackFlag)
                            {
                                if (Time <= 60)
                                {
                                    NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                                    drawData.AngledPerspective = true;
                                }
                                else if (drawData.AngledPerspective)
                                    drawData.AngledPerspective = MathF.Abs(Main.LocalPlayer.Center.X - NPC.Center.X) > 180;
                            }

                            if (jumpLanded)
                            {
                                ChangeAttackStateTo(GetProximityAttack(NPC), -30);
                                return;
                            }
                            break;
                        
                        case UnofficialRajahSubState.Jump_Over:
                            NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                            drawData.AngledPerspective = MathF.Abs(Main.LocalPlayer.Center.X - NPC.Center.X) > 180;

                            goal = Main.LocalPlayer.Center + new Vector2(Math.Sign(Main.LocalPlayer.Center.X - NPC.Center.X) * 480f, -120f);
                            JumpBehavior(goal, 0.6f, 18f, (int)Time, false, out jumpLanded);
                            if (jumpLanded)
                            {
                                if (SubAttackCounter++ == 1)
                                {
                                    UnofficialRajahSubState nextState = AttackCounter % 2 == 0 ? UnofficialRajahSubState.Jump_Spam : UnofficialRajahSubState.Jump_Targeted;
                                    ChangeAttackStateTo(nextState, -60);
                                    return;
                                }
                                else
                                    Time = -60;
                            }
                            if (Time > 0 && NPC.velocity.Y != NPC.oldVelocity.Y && Time % 4 == 0)
                            {
                                Vector2 projVelocity = Vector2.UnitY.RotatedBy(Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2)) * 3f;
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0.2f);
                            }
                            break;
                        
                        case UnofficialRajahSubState.Jump_Spam:
                            goal = Main.LocalPlayer.Center + Vector2.UnitX * MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X) * 48f;
                            JumpBehavior(goal, 1f, 24f, (int)Time, false, out jumpLanded);

                            if (SubAttackCounter <= 0 && Time <= 60)
                            {
                                NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                                drawData.AngledPerspective = true;
                            }
                            else if (drawData.AngledPerspective)
                                drawData.AngledPerspective = MathF.Abs(Main.LocalPlayer.Center.X - NPC.Center.X) > 180;

                            if (jumpLanded)
                            {
                                Time = -1;
                                SubAttackCounter++;
                                if (SubAttackCounter >= 3)
                                {
                                    ChangeAttackStateTo(GetProximityAttack(NPC), -30);
                                    return;
                                }
                            }
                            break;
                        
                        case UnofficialRajahSubState.Spear_Jump:
                            if (Time < 0)
                            {
                                NPC.velocity.X *= 0.85f;
                                NPC.noGravity = false;
                            }
                            else
                            {
                                goal = NPC.Center + new Vector2(MathF.Sign(NPC.Center.X - Main.LocalPlayer.Center.X) * 150f, -70f);
                                JumpBehavior(goal, 0.6f, 15f, (int)Time, false, out jumpLanded);

                                if (Time <= 0)
                                    NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);

                                drawData.AngledPerspective = true;

                                if (jumpLanded)
                                {
                                    ChangeAttackStateTo(UnofficialRajahSubState.Jump_Over, -45);
                                    return;
                                }

                                float rajahLifeRatio = NPC.life / (float)NPC.lifeMax;
                                int spearCount = rajahLifeRatio > 0.75f ? 1 : rajahLifeRatio > 0.5f ? 3 : 6;

                                bool throwTime = SubAttackCounter == 0 ? NPC.velocity.Y >= 2f && NPC.oldVelocity.Y < 2f : NPC.Center.Y > AttackValue;
                                if (SubAttackCounter < spearCount && throwTime)
                                {
                                    float innaccuracy = MathHelper.Lerp(0f, MathHelper.PiOver4 / 3f, SubAttackCounter / 6f);
                                    Vector2 projVelocity = GetHandPosition().DirectionTo(Main.LocalPlayer.Center).RotatedBy(Main.rand.NextFloat(-innaccuracy, innaccuracy)) * 24f;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_BaneOfTheBunny>(), 10, 0.3f, ai0: SubAttackCounter);
                                    if (SubAttackCounter == 0)
                                        AttackValue = NPC.Center.Y;
                                    NPC.velocity.X += MathF.Sign(NPC.velocity.X) / (float)(1 + SubAttackCounter);
                                    NPC.velocity.Y = -8f / (1 + SubAttackCounter);
                                    SubAttackCounter++;
                                }
                            }
                            break;
                        
                        case UnofficialRajahSubState.GroundSpikes:
                            if (Time < 0)
                            {
                                NPC.velocity.X *= 0.85f;
                                NPC.noGravity = false;
                            }
                            else if (Time == 0)
                            {
                                List<float> offsets = [];
                                for (int i = 1; i <= 5; i++)
                                {
                                    offsets.Add(i * 180);
                                    offsets.Add(i * -180);
                                }
                                //for (int i = 0; i < 6; i++)
                                //    offsets.RemoveAt(Main.rand.Next(offsets.Count));
                                offsets.Add(0f);
                                //offsets.Add(90);
                                //offsets.Add(-90);

                                foreach (float offset in offsets)
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), Main.LocalPlayer.Top + Vector2.UnitX * offset, Vector2.UnitY * -24f, ModContent.ProjectileType<RajahRabbit_Unofficial_GiantCarrot>(), 48, 1f, -1, 48, 1.6f);
                            }
                            else if (Time > 30)
                            {
                                ChangeAttackStateTo(UnofficialRajahSubState.Jump_Over, -45);
                                return;
                            }

                            NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                            drawData.AngledPerspective = true;

                            break;
                        
                        case UnofficialRajahSubState.Mace_Slam:
                            if (Time < 0)
                            {
                                NPC.velocity.X *= 0.85f;
                                NPC.noGravity = false;
                            }
                            else if (!AttackFlag)
                            {
                                goal = NPC.Center + new Vector2(MathF.Sign(NPC.Center.X - Main.LocalPlayer.Center.X) * 240f, -70f);
                                JumpBehavior(goal, 0.4f, 12f, (int)Time, false, out jumpLanded);

                                if (Time <= 0)
                                    NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);

                                drawData.AngledPerspective = true;

                                if (Time == 0)
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), Vector2.Zero, ModContent.ProjectileType<RajahRabbit_Unofficial_ThePunisher>(), 30, 1f, ai0: NPC.whoAmI, ai1: 300f, ai2: 30);

                                if (jumpLanded)
                                {
                                    AttackFlag = true;
                                    Time = -1;
                                }
                            }
                            else
                            {
                                NPC.velocity.X *= 0.85f;
                                NPC.noGravity = false;

                                if (Time == 0)
                                {
                                    RajahRabbit_Unofficial_ThePunisher mace = null;
                                    foreach (Projectile p in Main.ActiveProjectiles)
                                    {
                                        if (p.type == ModContent.ProjectileType<RajahRabbit_Unofficial_ThePunisher>() && p.ai[0] == NPC.whoAmI)
                                        {
                                            mace = p.ModProjectile as RajahRabbit_Unofficial_ThePunisher;
                                            break;
                                        }
                                    }

                                    mace.MyState = RajahRabbit_Unofficial_ThePunisher.PunisherState.OverheadSwing;
                                    mace.Time = 0;
                                }

                                if (Time > 60)
                                {
                                    ChangeAttackStateTo(UnofficialRajahSubState.Jump_Over, -45);
                                    return;
                                }
                            }
                            break;

                        case UnofficialRajahSubState.Wounded:
                            if(Time < 0)
                            {
                                if (NPC.velocity.Y == 0 && NPC.oldVelocity.Y > 0)
                                {
                                    IdealRotation = 0f;
                                    NPC.velocity.X *= 0.9f;
                                    if (MathF.Abs(NPC.velocity.X) < 0.05f)
                                        NPC.velocity = Vector2.Zero;
                                }
                                else
                                {
                                    NPC.velocity.X *= 0.99f;
                                    IdealRotation = 0.06f * NPC.velocity.X;
                                }
                            }
                            else
                            {
                                if (Time == 0)
                                    NPC.velocity = Vector2.Zero;

                                goal = NPC.Center + Vector2.UnitX * MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X) * -240f;

                                if ((Time + 60) > RajahRabbit_Unofficial_BaneOfTheBunny_Stolen.ImpaleTime - 60)
                                {
                                    float wrapUpTime = (Time + 60) - (RajahRabbit_Unofficial_BaneOfTheBunny_Stolen.ImpaleTime - 60);

                                    if (SubAttackCounter != -1)
                                    {
                                        JumpBehavior(goal, 0.6f, 12f, SubAttackCounter++, false, out jumpLanded);
                                        if (jumpLanded)
                                            SubAttackCounter = -10;
                                    }
                                    else
                                    {
                                        NPC.velocity.X *= 0.85f;
                                        NPC.noGravity = false;
                                    }

                                    if (wrapUpTime > 60)
                                    {
                                        ChangeAttackStateTo(UnofficialRajahSubState.Jump_Over, -45);
                                        return;
                                    }
                                }
                                else
                                {
                                    JumpBehavior(goal, 0.6f, 12f, SubAttackCounter++, false, out jumpLanded);
                                    if (jumpLanded)
                                        SubAttackCounter = -18;

                                    NPC.spriteDirection = NPC.direction = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                                    drawData.AngledPerspective = true;

                                    if(NPC.velocity.Y > 0 && NPC.oldVelocity.Y <= 0)
                                    {
                                        float spread = MathHelper.PiOver4 / 2f;
                                        Vector2 dir = GetHandPosition().DirectionTo(Main.LocalPlayer.Center);
                                        for(int i = -2; i <= 2; i++)
                                        {
                                            Vector2 velocity = dir.RotatedBy(spread * i) * 6f;
                                            Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), velocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0f);
                                        }
                                    }
                                }
                            }
                            break;
                    }

                    //Main.NewText(Time);
                    //Main.NewText(FrameLoops[FrameX]);
                    //CurrentAnimation = AnimationState.Idle;
                    //JumpBehavior();
                    //NPC.Center = Main.LocalPlayer.Center - Vector2.UnitY * NPC.height * 1.25f;
                    //NPC.rotation = (NPC.position - NPC.oldPosition).X * 0.1f;
                    //NPC.scale = MathHelper.Lerp(0.75f, 1.25f, MathF.Sin(Time * 0.05f) / 2f + 0.5f);
                    break;
                case UnofficialRajahState.Flying:
                    NPC.spriteDirection = NPC.direction = 1;
                    drawData.AngledPerspective = false;

                    if (drawData.CurrentAnimation is not RajahAnimation_Idle_Fly)
                        drawData.Play<RajahAnimation_Idle_Fly>();

                    if(Time < 0)
                        AerialIdleBehavior(Main.LocalPlayer.Center - Vector2.UnitY * 270f, 16f, 0.4f, true);
                    else
                        switch (subState)
                        {
                            case UnofficialRajahSubState.Aerial_Idle:
                                AerialIdleBehavior(Main.LocalPlayer.Center - Vector2.UnitY * 270f, 16f, 0.4f, true);

                                if (Time >= 240)
                                {
                                    AttackCounter++;
                                    subState = Main.rand.NextBool() ? UnofficialRajahSubState.CarrotBarrage : UnofficialRajahSubState.DiveBomb;// AttackCounter % 6;
                                    Time = 0;
                                    Exhaustion = 1;
                                    NPC.velocity.Y = 0f;
                                    return;
                                }
                                break;
                            case UnofficialRajahSubState.DiveBomb:
                                AerialDiveBehavior(Main.LocalPlayer.Center, (int)Time, 5f, 0.4f, out bool diveEnded);
                                NPC.damage = NPC.defDamage;
                                if (diveEnded)
                                {
                                    Time = -48;
                                    Exhaustion++;
                                    AttackCounter++;
                                    if (Exhaustion >= ExhaustionCap)
                                    {
                                        subState = UnofficialRajahSubState.Aerial_Idle;
                                        Time = -120;
                                    }
                                    else if (Exhaustion + 1 < ExhaustionCap && Main.rand.NextBool())
                                        subState = UnofficialRajahSubState.Mace_Spin;
                                    else
                                        subState = UnofficialRajahSubState.Spear_Throw;
                                    return;
                                }
                                break;
                            case UnofficialRajahSubState.Spear_Throw:
                                int wrappedTime = (int)Time % 150;
                                if (wrappedTime == 0)
                                    SubAttackCounter = MathF.Sign(Main.LocalPlayer.Center.X - NPC.Center.X);
                                if (wrappedTime < 90)
                                    AerialIdleBehavior(Main.LocalPlayer.Center - (Vector2.UnitX * 540f * SubAttackCounter), 10f, 0.6f, false);
                                else
                                {
                                    NPC.velocity *= 0.95f;
                                    IdealRotation = (NPC.position - NPC.oldPosition).X * 0.02f;
                                    if(wrappedTime == 90 || wrappedTime == 149)
                                    {
                                        float spread = MathHelper.PiOver4 / 2f;
                                        Vector2 dir = GetHandPosition().DirectionTo(Main.LocalPlayer.Center);
                                        for (int i = -2; i <= 2; i++)
                                        {
                                            Vector2 velocity = dir.RotatedBy(spread * i) * 6f;
                                            Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), velocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0f);
                                        }
                                    }
                                    else if (wrappedTime == 120)
                                    {
                                        Vector2 projVelocity = GetHandPosition().DirectionTo(Main.LocalPlayer.Center) * 24f;
                                        Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_BaneOfTheBunny>(), 10, 0.3f, ai0: 1);
                                    }

                                }

                                if (Time > 750)
                                {
                                    Time = 0;
                                    Exhaustion++;
                                    AttackCounter++;
                                    if (Exhaustion >= ExhaustionCap)
                                    {
                                        subState = UnofficialRajahSubState.Aerial_Idle;
                                        Time = -120;
                                    }
                                    else if (Exhaustion + 1 < ExhaustionCap && Main.rand.NextBool())
                                    {
                                        subState = UnofficialRajahSubState.Mace_Spin;
                                    }
                                    else
                                    {
                                        subState = UnofficialRajahSubState.DiveBomb;
                                        NPC.velocity.Y = 0f;
                                    }
                                    return;
                                }
                                break;
                            case UnofficialRajahSubState.Mace_Spin:
                                if (Time == 0)
                                    SubAttackCounter = 0;

                                Vector2 fromPlayer = NPC.DirectionFrom(Main.LocalPlayer.Center);
                                NPC.velocity = ((Main.LocalPlayer.Center - Vector2.UnitX * NPC.width / 2f + fromPlayer * 180f) - NPC.Center) / 30f;
                                IdealRotation = (NPC.position - NPC.oldPosition).X * 0.02f;

                                if (Time == 70)
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), GetHandPosition(), Vector2.Zero, ModContent.ProjectileType<RajahRabbit_Unofficial_ThePunisher>(), 30, 1f, -1, NPC.whoAmI, 240);

                                if (Time > 70)
                                {
                                    bool anyFlail = false;
                                    foreach (Projectile p in Main.ActiveProjectiles)
                                        if (p.type == ModContent.ProjectileType<RajahRabbit_Unofficial_ThePunisher>())
                                        {
                                            anyFlail = true;
                                            break;
                                        }
                                    if (!anyFlail)
                                    {
                                        Time = 0;
                                        Exhaustion++;
                                        AttackCounter++;
                                        if (Exhaustion >= ExhaustionCap)
                                        {
                                            subState = UnofficialRajahSubState.Aerial_Idle;
                                            Time = -120;
                                            SubAttackCounter = 0;
                                        }
                                        else if (++SubAttackCounter >= 3 && Main.rand.NextBool())
                                        {
                                            subState = UnofficialRajahSubState.Mace_Spin;
                                            Time = 10;
                                        }
                                        else
                                        {
                                            SubAttackCounter = 0;
                                            bool close = NPC.DistanceSQ(Main.LocalPlayer.Center) < 32400;// 180^2
                                            if (close)
                                            {
                                                subState = UnofficialRajahSubState.DiveBomb;
                                                NPC.velocity.Y = 0f;
                                            }
                                            else
                                            {
                                                if (NPC.Center.Y < Main.LocalPlayer.Center.Y - 120)
                                                {
                                                    subState = UnofficialRajahSubState.CarrotBarrage;
                                                    NPC.velocity.Y = -12f;
                                                }
                                                else
                                                    subState = UnofficialRajahSubState.Spear_Throw;
                                            }
                                            Time = 0;
                                        }
                                        return;                                    
                                    }
                                }
                                break;
                            case UnofficialRajahSubState.CarrotBarrage:
                                AerialDiveBehavior(Main.LocalPlayer.Center - Vector2.UnitY * 270f, (int)Time, 8f, 0.4f, out diveEnded);
                                if (diveEnded)
                                {
                                    Time = -48;
                                    Exhaustion++;
                                    AttackCounter++;
                                    if (Exhaustion >= ExhaustionCap)
                                    {
                                        subState = UnofficialRajahSubState.Aerial_Idle;
                                        Time = -120;
                                    }
                                    else if (Exhaustion + 1 < ExhaustionCap && Main.rand.NextBool())
                                        subState = UnofficialRajahSubState.Mace_Spin;
                                    else
                                        subState = UnofficialRajahSubState.Spear_Throw;
                                    return;
                                }
                                else if (SubAttackCounter == MathF.Sign(NPC.velocity.X) && Time % 4 == 0)
                                {
                                    Vector2 projVelocity = Vector2.UnitY.RotatedBy(Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2)) * 3f;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0.1f);

                                    projVelocity = Vector2.UnitY.RotatedBy(Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2)) * -3f;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, projVelocity, ModContent.ProjectileType<RajahRabbit_Unofficial_Carrot>(), 10, 0.3f, ai0: 0.1f);
                                }
                                break;
                        }
                    break;
                case UnofficialRajahState.Test:
                    //NPC.Center = Main.LocalPlayer.Center - Vector2.UnitY * 210;
                    //NPC.rotation = (NPC.position.X - NPC.oldPosition.X) * 0.015f;
                    //if (drawData.CurrentAnimation is not RajahAnimation_Idle_Fly)
                    //    drawData.Play<RajahAnimation_Idle_Fly>();

                    //NPC.noTileCollide = drawData.Flying = true;
                    //NPC.damage = 0;

                    //drawData.AngledPerspective = true;
                    //NPC.spriteDirection = -1;

                    /*
                    if (Time % 60 == 0)
                    {
                        drawData.AngledPerspective = !drawData.AngledPerspective;                    
                        if (Time % 120 == 0)
                            NPC.spriteDirection = -NPC.spriteDirection;
                    }
                    */
                    break;
            }

            NPC.rotation = NPC.rotation.AngleLerp(IdealRotation, 0.1f);
            Time++;
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if(projectile.type == ModContent.ProjectileType<RajahRabbit_Unofficial_BaneOfTheBunny_Stolen>())
            {
                ChangeAttackStateTo(UnofficialRajahSubState.Wounded, 0);
                Vector2 projHeading = projectile.oldVelocity.SafeNormalize(Vector2.UnitX * MathF.Sign(projectile.oldVelocity.X));
                NPC.velocity = new Vector2(projHeading.X * 12f, -6f);
                NPC.noGravity = false;
                Time = -60;
            }
        }

        private void JumpBehavior(Vector2 jumpGoal, float gravity, float jumpSpeed, int jumpTime, bool canSlam, out bool jumpLanded)
        {
            NPC.noGravity = true;
            jumpLanded = false;

            if (jumpTime < 0)
            {
                NPC.velocity.X *= 0.85f;
                NPC.noGravity = false;
            }

            if (jumpTime == 0)
            {
                NPC.velocity.X = 0f;
                drawData.AnimationDuration = 30;
                drawData.Play<RajahAnimation_Jump_Setup>();
            }

            if (jumpTime == 52)
                drawData.Play<RajahAnimation_Jump_Launch>();

            if (jumpTime == 60)
            {
                if (!MathUtils.TryGetLaunchVelocity(jumpGoal - NPC.Center, jumpSpeed, gravity, out NPC.velocity) || (Math.Abs(NPC.velocity.X) > 30f && Main.LocalPlayer.velocity.Y != Main.LocalPlayer.oldVelocity.Y))
                {
                    NPC.velocity = Vector2.UnitY * -24;
                    Time = 0;
                    MyState = UnofficialRajahState.Flying;
                    subState = UnofficialRajahSubState.Aerial_Idle;
                    return;
                }
                //Main.NewText(NPC.velocity.X);
                IdealRotation = NPC.velocity.Y * 0.001f * -NPC.velocity.X;
            }
            else if (jumpTime > 60)
            {
                if (NPC.velocity.X == 0 && NPC.oldVelocity.X != 0)
                    NPC.velocity.X = NPC.oldVelocity.X;
                IdealRotation = NPC.velocity.Y * 0.001f * -NPC.velocity.X;
                if (NPC.velocity.Y == 0 && NPC.oldVelocity.Y > 0)
                {
                    drawData.Play<RajahAnimation_Jump_Land>();
                    jumpLanded = true;
                    NPC.velocity.Y = 0;
                    NPC.rotation /= 2f;
                    IdealRotation = 0f;
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                    for (int num622 = (int)NPC.position.X - 20; num622 < (int)NPC.position.X + NPC.width + 40; num622 += 20)
                    {
                        for (int num623 = 0; num623 < 4; num623++)
                        {
                            int num624 = Dust.NewDust(new Vector2(NPC.position.X - 20f, NPC.position.Y + NPC.height), NPC.width + 20, 4, DustID.Smoke, 0f, 0f, 100);
                            Main.dust[num624].velocity *= 0.2f;
                        }
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), num622 - 20, NPC.position.Y + NPC.height - 8f, 0, 0, ModContent.ProjectileType<RajahRabbit_Stomp>(), 20, 6, Main.myPlayer, 0, 0);
                        if (!Main.dedServ)
                        {
                            int num625 = Gore.NewGore(NPC.GetSource_FromThis(), new Vector2(num622 - 20, NPC.position.Y + NPC.height - 8f), default, Main.rand.Next(61, 64), 1f);
                            Main.gore[num625].velocity *= 0.4f;
                        }
                    }

                    if(AttackFlag)
                    {
                        for (int i = -5; i <= 5; i++)
                        {
                            if (Math.Abs(i) <= 1)
                                continue;

                            Vector2 offset = Vector2.UnitX * (64 * MathF.Sign(i) + (96 * i));
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + offset, Vector2.UnitY * -24f, ModContent.ProjectileType<RajahRabbit_Unofficial_GiantCarrot>(), 40, 1f, -1, 56 - MathF.Abs(8 * i), 1.6f);
                        }
                    }

                    AttackFlag = false;
                }
                else
                {
                    float fallSpeed = gravity * 2f;
                    if (!AttackFlag)
                    {
                        fallSpeed = gravity;
                        bool canGroundPound = canSlam && Math.Abs(NPC.velocity.X) < 16f && NPC.velocity.Y > -4f && (Main.LocalPlayer.Center.Y - NPC.Center.Y > 240f);
                        if (canGroundPound)
                        {
                            bool inGroundPoundRange = MathF.Abs(NPC.Center.X - Main.LocalPlayer.Center.X) < NPC.width / 3;
                            if (inGroundPoundRange)
                            {
                                drawData.Play<RajahAnimation_Jump_GroundPound>();
                                NPC.velocity = Vector2.UnitY * -8;
                                fallSpeed = 0f;
                                AttackFlag = true;

                                NPC.spriteDirection = NPC.direction = 1;
                                drawData.AngledPerspective = false;
                            }
                        }
                    }

                    /*
                    float maxFallSpeed = 24f;
                    if (NPC.velocity.Y < maxFallSpeed)
                    {
                        if (NPC.velocity.Y + fallSpeed > maxFallSpeed)
                            NPC.velocity.Y = maxFallSpeed;
                        else
                            NPC.velocity.Y += fallSpeed;
                    }
                    */
                    NPC.velocity.Y += fallSpeed;

                    if (Framing.GetTileSafely(NPC.Bottom + Vector2.UnitY * NPC.velocity.Y).IsTileSolid())
                        NPC.velocity.Y = 16f;
                }
            }
        }

        private void AerialIdleBehavior(Vector2 goalPosition, float maxSpeed, float accel, bool innacurateX)
        {
            if (innacurateX)
            {
                NPC.velocity.X += NPC.DirectionTo(goalPosition).X * accel;
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -maxSpeed, maxSpeed);
                NPC.velocity.Y = (goalPosition - NPC.Center).Y / 36f;
            }
            else
            {
                NPC.velocity.X = (goalPosition - NPC.Center).X / 36f;
                NPC.velocity.Y += NPC.DirectionTo(goalPosition).Y * accel;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxSpeed, maxSpeed);
            }
            IdealRotation = (NPC.position - NPC.oldPosition).X * 0.02f;

            if (Main.LocalPlayer.velocity.Y == 0 && Main.LocalPlayer.oldVelocity.Y == 0)
            {
                bool inGroundPoundRange = MathF.Abs(NPC.Center.X - Main.LocalPlayer.Center.X) < NPC.width / 3;
                if (TargetGroundedCounter++ >= 60 && inGroundPoundRange)
                {
                    MyState = UnofficialRajahState.Grounded;
                    subState = UnofficialRajahSubState.Jump_Targeted;
                    drawData.Play<RajahAnimation_Jump_GroundPound>();
                    NPC.velocity = new Vector2(NPC.velocity.X / 4f, -16f);
                    AttackFlag = true;
                    Time = 60;
                    AttackCounter = 0;
                    SubAttackCounter = 0;
                    AttackValue = 0f;
                    NPC.rotation = IdealRotation = 0f;
                }
            }
            else
                TargetGroundedCounter = 0;
        }

        private void AerialDiveBehavior(Vector2 target, int diveTime, float maxYSpeed, float yAccel, out bool diveEnded)
        {
            diveEnded = false;
            if (diveTime == 0)
            {
                SubAttackCounter = MathF.Sign(target.X - NPC.Center.X);
                NPC.velocity = new Vector2(-SubAttackCounter * 20f, NPC.velocity.Y);//Main.rand.NextFloat(-5f, 0f));
                IdealRotation = MathHelper.PiOver2 * SubAttackCounter;
            }
            else
            {
                NPC.velocity.X += SubAttackCounter * 0.5f;
                Vector2 toTarget = target - NPC.Center;
                NPC.velocity.Y += MathF.Sign(toTarget.Y) * yAccel;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxYSpeed, maxYSpeed);
                if ((SubAttackCounter == -1 && toTarget.X > 600) || SubAttackCounter == 1 && toTarget.X < -600)
                    diveEnded = true;
            }
        }

        private void ChangeAttackStateTo(UnofficialRajahSubState newState, int newTime = 0)
        {
            subState = newState;
            Time = newTime;
            AttackCounter++;
            SubAttackCounter = 0;
            AttackFlag = false;
        }

        private static UnofficialRajahSubState GetProximityAttack(NPC rajah)
        {
            //Main.NewText("X Diff: " + Math.Abs(NPC.Center.X - Main.LocalPlayer.Center.X));
            //Main.NewText("Y Diff: " + Main.LocalPlayer.Bottom.Y - NPC.Bottom.Y);

            if (Main.LocalPlayer.Bottom.Y - rajah.Bottom.Y < -300)
                return UnofficialRajahSubState.Spear_Jump;
            else
            {
                float xDist = Math.Abs(rajah.Center.X - Main.LocalPlayer.Center.X);
                return xDist switch
                {
                    < 240 => UnofficialRajahSubState.Mace_Slam,
                    < 560 => UnofficialRajahSubState.Spear_Jump,
                    _ => UnofficialRajahSubState.GroundSpikes,
                };
            }
        }

        private void Roar()
        {
            SoundEngine.PlaySound(NPC.DeathSound, NPC.Center);
            drawData.BeginRoar();
        }

        internal Vector2 GetHandPosition(bool right = true)
        {
            int legFrame = (int)DrawData.CurrentLegs;
            int legOffset = RajahDrawSystem.LegOffsetsFromGround[legFrame < 0 ? 0 : legFrame];
            bool angled = DrawData.AngledPerspective;

            Vector2 torsoPos = NPC.Center + new Vector2(1, legOffset + DrawData.TorsoYOffset - 6);

            bool flipped = NPC.SpriteEffectDirection(true) == SpriteEffects.FlipHorizontally;
            bool rightSide = right != flipped;
            float sideRot = RajahDrawingUtils.GetArmRotation(DrawData, NPC, rightSide);

            if (rightSide)
            {
                Vector2 armOrigin = torsoPos + new Vector2(31, -14).ModifyOffsetWithNPC(NPC);
                if (angled)
                    armOrigin += new Vector2(-10, -4).ModifyOffsetWithNPC(NPC);

                Vector2 toHand;
                if (angled)
                    toHand = Vector2.UnitX.RotatedBy(-MathHelper.Pi / 7f + sideRot) * 48f;
                else
                    toHand = Vector2.UnitX.RotatedBy(-MathHelper.Pi / 12f + sideRot) * 68f;

                return armOrigin + toHand.ModifyOffsetWithNPC(NPC);
            }
            else
            {
                Vector2 armOrigin = torsoPos + new Vector2(-31, -14).ModifyOffsetWithNPC(NPC);
                if (angled)
                    armOrigin += new Vector2(8, 0).ModifyOffsetWithNPC(NPC);

                Vector2 toHand = (-Vector2.UnitX).RotatedBy(MathHelper.Pi / 12f + sideRot) * 68f;

                return armOrigin + toHand.ModifyOffsetWithNPC(NPC);
            }
        }

        public override void FindFrame(int frameHeight)
        {
            drawData.UpdateAnimation(NPC);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            spriteBatch.DrawRajah(this, screenPos, drawColor);
            return false;
        }
    }
}
