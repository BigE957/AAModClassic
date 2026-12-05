using AAModClassic._Content.Bunny.__Hardmode.NPCs.__BossRajahRabbit;
using AAModClassic._CrossMod.Fables;
using AAModClassic.Effects;
using AAModClassic.Music;
using AAModClassic.Particles;
using AAModClassic.Particles.Types;
using AAModClassic.Utilities;
using AAModClassic.Utilities.AbstractsLikeDigitalCircus.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial : ModNPC
    {
        private static Asset<Texture2D> Ears;
        private static Asset<Texture2D> Head;
        private static Asset<Texture2D> Torso;
        private static Asset<Texture2D> Arm_Left;
        private static Asset<Texture2D> Arm_Right;
        private static Asset<Texture2D> Leg_Left;
        private static Asset<Texture2D> Leg_Right;
        private static Asset<Texture2D> Cloak_Front;
        private static Asset<Texture2D> Cloak_Back;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            this.HideFromBestiary();

            if (!Main.dedServ)
            {
                string path = "AAModClassic/_Unofficial/Content/Bunny/__Hardmode/NPCs/BossRajahRabbit/RajahRabbit_Unofficial_";
                Ears = ModContent.Request<Texture2D>(path + "Ears");
                Head = ModContent.Request<Texture2D>(path + "Head");
                Torso = ModContent.Request<Texture2D>(path + "Torso");
                Arm_Left = ModContent.Request<Texture2D>(path + "Arm_Left");
                Arm_Right = ModContent.Request<Texture2D>(path + "Arm_Right");
                Leg_Left = ModContent.Request<Texture2D>(path + "Leg_Left");
                Leg_Right = ModContent.Request<Texture2D>(path + "Leg_Right");
                Cloak_Front = ModContent.Request<Texture2D>(path + "Cloak_Front");
                Cloak_Back = ModContent.Request<Texture2D>(path + "Cloak_Back");
            }
        }

        public enum UnofficialRajahState
        {
            Spawn,
            Test
        }
        public UnofficialRajahState MyState { get => (UnofficialRajahState)NPC.ai[3]; set => NPC.ai[3] = (float)value; }
        public ref float Time => ref NPC.ai[2];

        /*
        private static int[] FrameCounts => [4, 3, 4, 8, 4, 3, 4, 8, 1];
        private static bool[] FrameLoops => [true, false, false, true, true, false, false, true, false];
        private static int[] FrameDelays => [7, 4, 2, 7, 7, 4, 2, 7, 7];
        */
        private enum AnimationState
        {
            Seethe,
            Idle,
            JumpSetup,
            JumpLaunch,
            JumpLand
        }
        private AnimationState CurrentAnimation = AnimationState.Idle;
        
        private enum FaceState
        {
            Default,
            Roar,
            Seethe
        }
        private FaceState CurrentFaceState = FaceState.Default;
        private int RoarTime = 0;
        private int RoarDelay = 0;

        private float LeftArmRotation = 0f;
        private float previousAnimEndLeftArmRot = 0f;
        private float RightArmRotation = 0f;
        private float previousAnimEndRightArmRot = 0f;

        private float TorsoYOffset = 0f;
        
        private enum LegState
        {
            Crouch,
            StandingShort,
            StandingTall,
            Jumping,
            InAir
        }
        private LegState CurrentLegState = LegState.StandingTall;
        private static int[] LegOffsetsFromGround => [14, 12, 10, 6, 2];

        public override void SetDefaults()
        {
            NPC.width = 130;
            NPC.height = 212;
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
            switch (MyState)
            {
                case UnofficialRajahState.Spawn:
                    if(Time < 180)
                    {
                        CurrentAnimation = AnimationState.Seethe;

                        float moveLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 60f, 0f, 1f));
                        float effectLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 120f, 0f, 1f));
                        VignetteSystem.SetVignette(effectLerp, NPC.Center);
                        CameraSystem.InterpolateCamera(NPC.Center, moveLerp);
                        CameraSystem.Zoom = effectLerp * 1.5f;

                        if(Time == 0)
                            CameraSystem.StartRampingScreenShake(NPC.Center, Vector2.UnitX, 0.75f, 1.25f, 6f, 270);

                        if (Time == 160)
                            Roar();
                    }
                    else if(Time == 180)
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
                    else if(Time < 330)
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
                        MyState = UnofficialRajahState.Test;
                        CurrentAnimation = AnimationState.Idle;
                        Time = -120;
                        Music = MusicManagementSystem.MusicSlots["Rajah"];
                        //NPC.Transform(ModContent.NPCType<RajahRabbit>());
                        return;
                    }
                    break;
                case UnofficialRajahState.Test:
                    //JumpBehavior();
                    //Main.NewText(Time);
                    //Main.NewText(FrameLoops[FrameX]);
                    //CurrentAnimation = AnimationState.Idle;
                    JumpBehavior();
                    break;
            }
            Time++;
        }
   
        private void JumpBehavior()
        {
            if (Time == 0)
            {
                AnimationDuration = 30;
                CurrentAnimation = AnimationState.JumpSetup;
            }

            if(Time == 52)
                CurrentAnimation = AnimationState.JumpLaunch;

            if (Time == 60)
            {
                if(!MathUtils.TryGetLaunchVelocity(Main.LocalPlayer.Center - NPC.Center, 15f, 0.3f, out NPC.velocity))
                    NPC.velocity = Vector2.UnitY * -15f;
            }
            else if (Time > 60 && NPC.velocity.Y == 0 && NPC.oldVelocity.Y > 0)
            {
                CurrentAnimation = AnimationState.JumpLand;
                NPC.velocity.X = 0f;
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
                Time = -80;
            }
        }

        private void Roar()
        {
            SoundEngine.PlaySound(NPC.DeathSound, NPC.Center);
            RoarDelay = 20;
            RoarTime = 150;
        }

        private AnimationState previousAnimation = AnimationState.Idle;
        private int FrameState = 0;
        private int AnimationDuration = 60;
        public override void FindFrame(int frameHeight)
        {
            if (CurrentAnimation != previousAnimation)
            {
                NPC.frameCounter = 0;
                previousAnimEndLeftArmRot = LeftArmRotation;
                previousAnimEndRightArmRot = RightArmRotation;
            }

            int frameCounter = (int)NPC.frameCounter;

            if (RoarDelay > 0)
                RoarDelay--;
            else if (RoarTime > 0)
                RoarTime--;

            int rajahFrameWidth = TextureAssets.Npc[NPC.type].Width() / 9;
            NPC.frame.Width = rajahFrameWidth;

            if (RoarTime > 0 && RoarDelay == 0)
                CurrentFaceState = FaceState.Roar;
            else
                CurrentFaceState = FaceState.Default;

            switch (CurrentAnimation)
            {
                case AnimationState.Idle:
                    int wrappedTime = frameCounter % 10;
                    float animationRatio = (frameCounter % 40) / 40f;

                    float goalRotLeft = MathF.Sin(animationRatio * MathHelper.TwoPi) * MathHelper.PiOver4 / 10f;
                    float goalRotRight = MathF.Sin(animationRatio * MathHelper.TwoPi) * -MathHelper.PiOver4 / 16f;

                    if (frameCounter < 24f)
                    {
                        LeftArmRotation = previousAnimEndLeftArmRot.AngleLerp(goalRotLeft, frameCounter / 24f);
                        RightArmRotation = previousAnimEndRightArmRot.AngleLerp(goalRotRight, frameCounter / 24f);
                    }
                    else
                    {
                        LeftArmRotation = goalRotLeft;
                        RightArmRotation = goalRotRight;
                    }

                    if (wrappedTime == 0)
                    {
                        if (++FrameState >= 4)
                            FrameState = 0;

                        CurrentLegState = FrameState switch
                        {
                            0 => LegState.Crouch,
                            2 => LegState.StandingTall,
                            _ => LegState.StandingShort
                        };
                    }
                    break;
                
                case AnimationState.Seethe:

                    bool useArmIn = frameCounter < 180;
                    float armInRatio = MathHelper.Clamp(frameCounter / 120f, 0f, 1f);
                    float armOutRatio = MathHelper.Clamp((frameCounter - 180) / 24f, 0f, 1f);

                    float rot;
                    if (useArmIn)
                    {
                        rot = MathHelper.Lerp(0f, MathHelper.PiOver4, MathUtils.SineInOutEasing(armInRatio));
                        CurrentFaceState = FaceState.Seethe;
                    }
                    else
                        rot = MathHelper.Lerp(MathHelper.PiOver4, -MathHelper.PiOver4 / 2f, MathUtils.CircOutEasing(armOutRatio));

                    LeftArmRotation = rot;
                    RightArmRotation = -rot;

                    if (Time > 120)
                        break;
                    
                    wrappedTime = frameCounter % 8;
                    if(wrappedTime == 0)
                        CurrentLegState = CurrentLegState == LegState.StandingShort ? LegState.StandingTall : LegState.StandingShort;
                    
                    break;
                
                case AnimationState.JumpSetup:
                    animationRatio = MathHelper.Clamp(frameCounter / (float)AnimationDuration, 0f, 1f);
                    if (CurrentLegState > LegState.Crouch && frameCounter % (AnimationDuration / 3) == 0)
                        CurrentLegState--;

                    TorsoYOffset = MathHelper.Lerp(0f, 6f, MathUtils.SineOutEasing(animationRatio));
                    break;
                case AnimationState.JumpLaunch:
                    if (CurrentLegState < LegState.InAir && frameCounter % 4 == 0)
                        CurrentLegState++;

                    animationRatio = MathHelper.Clamp(frameCounter / 16f, 0f, 1f);
                    TorsoYOffset = MathHelper.Lerp(6f, -2f, MathUtils.SineInEasing(animationRatio));
                    break;
                case AnimationState.JumpLand:
                    if (frameCounter < 10f)
                    {
                        switch(frameCounter)
                        {
                            case 0:
                                CurrentLegState = LegState.Jumping;
                                break;
                            case 2:
                                CurrentLegState = LegState.StandingTall;
                                break;
                            case 4:
                                CurrentLegState = LegState.StandingShort;
                                break;
                            case 6:
                                CurrentLegState = LegState.Crouch;
                                break;
                        }
                        animationRatio = frameCounter / 10f;
                        TorsoYOffset = MathHelper.Lerp(-2f, 6f, MathUtils.SineOutEasing(animationRatio));
                    }
                    else if (frameCounter <= 20f)
                    {
                        animationRatio = (frameCounter - 10) / 10f;
                        TorsoYOffset = MathHelper.Lerp(6f, 0f, MathUtils.SineInOutEasing(animationRatio));
                        if(frameCounter == 15)
                            CurrentLegState = LegState.StandingShort; ;
                    }
                    else
                        CurrentAnimation = AnimationState.Idle;
                    break;
            }

            previousAnimation = CurrentAnimation;
            NPC.frameCounter++;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            SpriteEffects effects = NPC.SpriteEffectDirection(true);

            /*
            #region Base Sprite (Testing)
            Texture2D tex = TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            Rectangle frame = NPC.frame;
            Vector2 origin = frame.Size() * 0.5f;
            spriteBatch.Draw(tex, drawPos, frame, Color.Lime, NPC.rotation, origin, NPC.scale, effects, 0);
            #endregion
            */

            float legOriginYNorm = 0.25f;
            int index = (int)CurrentLegState;
            int legOffset = LegOffsetsFromGround[index < 0 ? 0 : index];

            Vector2 legsCenter = NPC.Bottom - Vector2.UnitY * ((Leg_Left.Size().Y / 5f * (1f - legOriginYNorm)) - legOffset);
            Vector2 torsoPos = NPC.Center + new Vector2(1, 10 + legOffset + TorsoYOffset);// + (MathF.Sin(Main.GlobalTimeWrappedHourly * 6f) * 4f));

            //Texture2D testCircle = ModContent.Request<Texture2D>("AAModClassic/Utilities/Metaballs/BasicCircle").Value;

            Vector2 cloakBackPos = torsoPos - Vector2.UnitY * 10 - screenPos;
            Vector2 cloakBackOrigin = Cloak_Back.Size() * new Vector2(0.5f, 0.12f);
            float cloakRot = MathF.Sin(Main.GlobalTimeWrappedHourly * 2f) * -MathHelper.PiOver4 / 6f;
            spriteBatch.Draw(Cloak_Back.Value, cloakBackPos, null, drawColor, cloakRot, cloakBackOrigin, NPC.scale, effects, 0);

            #region Legs
            Rectangle legLeftFrame = Leg_Left.Frame(1, 5, 0, (int)CurrentLegState);
            Vector2 leftLegOrigin = legLeftFrame.Size() * new Vector2(0.5f, legOriginYNorm);
            Vector2 leftLegDrawPos = legsCenter - Vector2.UnitX * 31 - screenPos;
            float legLeftRot = 0f;// MathF.Sin(Main.GlobalTimeWrappedHourly * 3f) * MathHelper.PiOver4 / 3f;
            spriteBatch.Draw(Leg_Left.Value, leftLegDrawPos, legLeftFrame, drawColor, legLeftRot, leftLegOrigin, NPC.scale, effects, 0);

            Rectangle legRightFrame = Leg_Right.Frame(1, 5, 0, (int)CurrentLegState);
            Vector2 rightLegOrigin = legRightFrame.Size() * new Vector2(0.5f, legOriginYNorm);
            Vector2 rightLegDrawPos = legsCenter + Vector2.UnitX * 33 - screenPos;
            float legRightRot = 0f;// MathF.Sin(Main.GlobalTimeWrappedHourly * 3f) * -MathHelper.PiOver4 / 3f;
            spriteBatch.Draw(Leg_Right.Value, rightLegDrawPos, legRightFrame, drawColor, legRightRot, rightLegOrigin, NPC.scale, effects, 0);
            #endregion

            Vector2 torsoDrawPos = torsoPos - screenPos;
            Vector2 torsoOrigin = Torso.Size() * 0.5f;
            spriteBatch.Draw(Torso.Value, torsoDrawPos, null, drawColor, 0f, torsoOrigin, NPC.scale, effects, 0);

            #region Arms
            Vector2 leftArmOrigin = Arm_Left.Size() * new Vector2(0.95f, 0.705f);
            Vector2 leftArmDrawPos = torsoPos + new Vector2(-31, -14) - screenPos;
            spriteBatch.Draw(Arm_Left.Value, leftArmDrawPos, null, drawColor, LeftArmRotation, leftArmOrigin, NPC.scale, effects, 0);

            Vector2 rightArmOrigin = Arm_Right.Size() * new Vector2(0.05f, 0.705f);
            Vector2 rightArmDrawPos = torsoPos + new Vector2(31, -14) - screenPos;
            spriteBatch.Draw(Arm_Right.Value, rightArmDrawPos, null, drawColor, RightArmRotation, rightArmOrigin, NPC.scale, effects, 0);
            #endregion

            Vector2 cloakFrontPos = torsoPos - Vector2.UnitY * 20 - screenPos;
            Vector2 cloakFrontOrigin = Cloak_Front.Size() * 0.5f;
            spriteBatch.Draw(Cloak_Front.Value, cloakFrontPos, null, drawColor, 0f, cloakFrontOrigin, NPC.scale, effects, 0);

            #region Head
            Vector2 headPos = torsoPos - Vector2.UnitY * 54 - screenPos;
            float headRot = 0f;// MathF.Sin(Main.GlobalTimeWrappedHourly * 2f) * MathHelper.PiOver4 / 6f;

            Rectangle earFrame = Ears.Frame(2, 4);
            Vector2 earOrigin = new(earFrame.Width / 2f, earFrame.Height + 8f);
            spriteBatch.Draw(Ears.Value, headPos, earFrame, drawColor, headRot, earOrigin, NPC.scale, effects, 0);

            Rectangle headFrame = Head.Frame(3, 1, (int)CurrentFaceState);
            Vector2 headOrigin = headFrame.Size() * new Vector2(0.5f, 0.58f);
            spriteBatch.Draw(Head.Value, headPos - Vector2.UnitX, headFrame, drawColor, headRot, headOrigin, NPC.scale, effects, 0);
            #endregion

            return false;
        }
    }
}
