using AAModClassic.Utilities;
using AAModClassic.Utilities.AbstractsLikeDigitalCircus.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria.ModLoader;
using static AAModClassic._Unofficial.Content.Bunny.RajahRendering.RajahDrawData;

namespace AAModClassic._Unofficial.Content.Bunny.RajahRendering
{
    public class RajahDrawSystem : ModSystem
    {
        internal static Asset<Texture2D> Ears;
        internal static Asset<Texture2D> HelicopterEars;
        internal static Asset<Texture2D> Head;
        internal static Asset<Texture2D> Torso;
        internal static Asset<Texture2D> Arm;
        internal static Asset<Texture2D> Leg;
        internal static readonly int[] LegOffsetsFromGround = [14, 12, 10, 6, 2];
        internal static Asset<Texture2D> Cloak_Front;
        internal static Asset<Texture2D> Cloak_Back;

        public override void PostSetupContent()
        {
            if (!Main.dedServ)
            {
                string path = "AAModClassic/_Unofficial/Content/Bunny/RajahRendering/RajahRabbit_Unofficial_";
                Ears = ModContent.Request<Texture2D>(path + "Ears");
                HelicopterEars = ModContent.Request<Texture2D>(path + "Ears_Helicopter");
                Head = ModContent.Request<Texture2D>(path + "Head");
                Torso = ModContent.Request<Texture2D>(path + "Torso");
                Arm = ModContent.Request<Texture2D>(path + "Arm");
                Leg = ModContent.Request<Texture2D>(path + "Leg");
                Cloak_Front = ModContent.Request<Texture2D>(path + "Cloak_Front");
                Cloak_Back = ModContent.Request<Texture2D>(path + "Cloak_Back");
            }
        }
    }

    public struct RajahDrawData
    {
        public RajahAnimation CurrentAnimation, PreviousAnimation;
        public int AnimationDuration;
        public int FrameState;
        public bool AngledPerspective;

        public bool Flying;
        public int FlyingTime;
        public float LeftEarRotation, PrevLeftEarRot;
        public float RightEarRotation, PrevRightEarRot;
        public enum RajahFace
        {
            Default,
            Roar,
            Seethe
        }
        public RajahFace CurrentFace;
        public float HeadRotation, PrevHeadRot;
        public int RoarTime;
        public int RoarDelay;
        public void BeginRoar() 
        { 
            RoarDelay = 20; 
            RoarTime = 150; 
        }

        public float LeftArmRotation, PrevLeftArmRot;
        public float RightArmRotation, PrevRightArmRot;

        public float TorsoYOffset;
        public float CloakRotation;
        public float CloakAngularVelocity, PrevCloakAngularVel;

        public enum RajahLegs
        {
            Crouch,
            StandingShort,
            StandingTall,
            Jumping,
            InAir
        }
        public RajahLegs CurrentLegs;
        public float LeftLegRotation, PrevLeftLegRot;
        public float RightLegRotation, PrevRightLegRot;

        public void Play<T>() where T : RajahAnimation<T>, new() => CurrentAnimation = RajahAnimation<T>.Instance;

        public void UpdateAnimation(NPC npc)
        {
            CurrentAnimation ??= RajahAnimation_Idle.Instance;

            if (CurrentAnimation != PreviousAnimation)
            {
                npc.frameCounter = 0;

                PrevLeftArmRot = LeftArmRotation;
                PrevRightArmRot = RightArmRotation;
                
                PrevLeftEarRot = LeftEarRotation;
                PrevRightEarRot = RightEarRotation;
                
                CurrentAnimation.OnEnter(ref this);
            }

            if (RoarDelay > 0)
                RoarDelay--;
            else if (RoarTime > 0)
                RoarTime--;

            if (Flying)
                FlyingTime++;
            else
                FlyingTime = 0;

            if (RoarTime > 0 && RoarDelay == 0)
                CurrentFace = RajahFace.Roar;
            else
                CurrentFace = RajahFace.Default;

            CurrentAnimation.Update(ref this, npc, (int)npc.frameCounter);

            float accelX = npc.velocity.X - PrevCloakAngularVel;
            PrevCloakAngularVel = MathHelper.Lerp(PrevCloakAngularVel, npc.velocity.X, 0.2f);

            float speedGate = 1f - MathHelper.Clamp(MathF.Abs(npc.velocity.X) / 1.5f, 0f, 1f);
            float sway = MathF.Sin(Main.GlobalTimeWrappedHourly * 2f) * -MathHelper.PiOver4 / 12f * speedGate;
            float target = npc.velocity.X * 0.025f + sway;

            CloakAngularVelocity += (target - CloakRotation) * 0.02f - CloakAngularVelocity * 0.17f + accelX * 0.0025f;
            CloakRotation += CloakAngularVelocity;
            CloakRotation = MathHelper.Clamp(CloakRotation, -0.6f, 0.6f);

            PreviousAnimation = CurrentAnimation;
            npc.frameCounter++;
        }
    }

    public interface IDrawRajah
    {
        NPC NPC { get; }
        ref RajahDrawData DrawData { get; }
    }

    #region Animations

    #region Base Class
    public abstract class RajahAnimation
    {
        public virtual void OnEnter(ref RajahDrawData drawData) { }
        public abstract void Update(ref RajahDrawData drawData, NPC npc, int time);
    }

    public abstract class RajahAnimation<T> : RajahAnimation where T : RajahAnimation<T>, new()
    {
        public static T Instance { get; } = new();
    }
    #endregion

    public class RajahAnimation_Idle : RajahAnimation<RajahAnimation_Idle>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            float armRatio = (time % 40) / 40f;
            float goalLeftArm = MathF.Sin(armRatio * MathHelper.TwoPi) * MathHelper.PiOver4 / 10f;
            float goalRightArm = MathF.Sin(armRatio * MathHelper.TwoPi) * -MathHelper.PiOver4 / 16f;

            float earRatio = (time % 80) / 80f;
            float goalLeftEar = MathF.Sin(earRatio * MathHelper.TwoPi) * MathHelper.PiOver4 / 30f;
            float goalRightEar = MathF.Sin(earRatio * MathHelper.TwoPi) * -MathHelper.PiOver4 / 20f;

            if (time < 24)
            {
                float lerp = MathUtils.SineOutEasing(time / 24f);
                drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(goalLeftArm, lerp);
                drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(goalRightArm, lerp);

                drawData.LeftEarRotation = drawData.PrevLeftEarRot.AngleLerp(goalLeftEar, lerp);
                drawData.RightEarRotation = drawData.PrevRightEarRot.AngleLerp(goalRightEar, lerp);
            }
            else 
            {
                drawData.LeftArmRotation = goalLeftArm; 
                drawData.RightArmRotation = goalRightArm;

                drawData.LeftEarRotation = goalLeftEar;
                drawData.RightEarRotation = goalRightEar;
            }

            if (time % 10 == 0)
            {
                drawData.FrameState = (drawData.FrameState + 1) % 4;
                drawData.CurrentLegs = drawData.FrameState switch
                {
                    0 => RajahLegs.Crouch,
                    2 => RajahLegs.StandingTall,
                    _ => RajahLegs.StandingShort
                };
            }
        }
    }

    public class RajahAnimation_Idle_Fly : RajahAnimation<RajahAnimation_Idle_Fly>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            float ratio = (time % 40) / 40f;
            float goalLeft = MathF.Sin(ratio * MathHelper.TwoPi) * MathHelper.PiOver4 / 10f;
            float goalRight = MathF.Sin(ratio * MathHelper.TwoPi) * -MathHelper.PiOver4 / 16f;

            if (time < 24)
            {
                drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(goalLeft, time / 24f);
                drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(goalRight, time / 24f);
            }
            else
            {
                drawData.LeftArmRotation = goalLeft;
                drawData.RightArmRotation = goalRight;
            }

            drawData.CurrentLegs = RajahLegs.InAir;

            drawData.TorsoYOffset = MathF.Sin(ratio * MathHelper.TwoPi) * 2f;
        }
    }

    public class RajahAnimation_Seethe : RajahAnimation<RajahAnimation_Seethe>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            bool useArmIn = time < 180;
            float armInRatio = MathHelper.Clamp(time / 120f, 0f, 1f);
            float armOutRatio = MathHelper.Clamp((time - 180) / 24f, 0f, 1f);

            float rot;
            if (useArmIn)
            {
                rot = MathHelper.Lerp(0f, MathHelper.PiOver4, MathUtils.SineInOutEasing(armInRatio));
                drawData.CurrentFace = RajahFace.Seethe;
            }
            else
                rot = MathHelper.Lerp(MathHelper.PiOver4, -MathHelper.PiOver4 / 2f, MathUtils.CircOutEasing(armOutRatio));

            drawData.LeftArmRotation = rot;
            drawData.RightArmRotation = -rot;

            if (time > 120)
                return;

            int wrappedTime = time % 8;
            if (wrappedTime == 0)
                drawData.CurrentLegs = drawData.CurrentLegs == RajahLegs.StandingShort ? RajahLegs.StandingTall : RajahLegs.StandingShort;

            float earRatio = time / 80f;
            float goalLeftEar = MathF.Sin(earRatio * MathHelper.TwoPi) * MathHelper.PiOver4 / 30f;
            float goalRightEar = MathF.Sin(earRatio * MathHelper.TwoPi) * -MathHelper.PiOver4 / 20f;
            drawData.LeftEarRotation = goalLeftEar;
            drawData.RightEarRotation = goalRightEar;
        }
    }

    public class RajahAnimation_Jump_Setup : RajahAnimation<RajahAnimation_Jump_Setup>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            float animationRatio = MathHelper.Clamp(time / (float)drawData.AnimationDuration, 0f, 1f);
            float ease = MathUtils.SineOutEasing(animationRatio);
            drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(-MathHelper.PiOver4 / 5f, ease);
            drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(MathHelper.PiOver4 / 5f, ease);

            drawData.LeftEarRotation = drawData.PrevLeftEarRot.AngleLerp(MathHelper.Pi / 50f, ease);
            drawData.RightEarRotation = drawData.PrevRightEarRot.AngleLerp(-MathHelper.Pi / 50f, ease);

            if (drawData.CurrentLegs > RajahLegs.Crouch && time % (drawData.AnimationDuration / 3) == 0)
                drawData.CurrentLegs--;

            drawData.TorsoYOffset = MathHelper.Lerp(0f, 6f, MathUtils.SineOutEasing(animationRatio));
        }
    }

    public class RajahAnimation_Jump_Launch : RajahAnimation<RajahAnimation_Jump_Launch>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            if (drawData.CurrentLegs < RajahLegs.InAir && time % 4 == 0)
                drawData.CurrentLegs++;

            float animationRatio = MathHelper.Clamp(time / 16f, 0f, 1f);
            drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(MathHelper.Pi / 7f, MathUtils.SineOutEasing(animationRatio));
            drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(-MathHelper.Pi / 7f, MathUtils.SineOutEasing(animationRatio));

            float earAngle = npc.velocity.Y * 0.015f;
            drawData.LeftEarRotation = drawData.LeftEarRotation.AngleLerp(earAngle, 0.1f);
            drawData.RightEarRotation = drawData.RightEarRotation.AngleLerp(-earAngle, 0.1f);        

            drawData.TorsoYOffset = MathHelper.Lerp(6f, -2f, MathUtils.SineInEasing(animationRatio));
        }
    }

    public class RajahAnimation_Jump_GroundPound : RajahAnimation<RajahAnimation_Jump_GroundPound>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            if (drawData.CurrentLegs > RajahLegs.StandingTall && time % 3 == 0)
                drawData.CurrentLegs--;

            float lerp = MathHelper.Clamp(time / 12f, 0f, 1f);
            drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(MathHelper.Pi / 3f, MathUtils.SineOutEasing(lerp));
            drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(-MathHelper.Pi / 3f, MathUtils.SineOutEasing(lerp));

            float earAngle = npc.velocity.Y * 0.015f;
            drawData.LeftEarRotation = drawData.LeftEarRotation.AngleLerp(earAngle, 0.1f);
            drawData.RightEarRotation = drawData.RightEarRotation.AngleLerp(-earAngle, 0.1f);
        }
    }

    public class RajahAnimation_Jump_Land : RajahAnimation<RajahAnimation_Jump_Land>
    {
        public override void Update(ref RajahDrawData drawData, NPC npc, int time)
        {
            if (time < 10f)
            {
                switch (time)
                {
                    case 0:
                        drawData.CurrentLegs = RajahLegs.Jumping;
                        break;
                    case 2:
                        drawData.CurrentLegs = RajahLegs.StandingTall;
                        break;
                    case 4:
                        drawData.CurrentLegs = RajahLegs.StandingShort;
                        break;
                    case 6:
                        drawData.CurrentLegs = RajahLegs.Crouch;
                        break;
                }
                float animationRatio = time / 10f;
                drawData.TorsoYOffset = MathHelper.Lerp(-2f, 6f, MathUtils.SineOutEasing(animationRatio));

                float lerp = MathHelper.Clamp(time / 6f, 0f, 1f);
                drawData.LeftArmRotation = drawData.PrevLeftArmRot.AngleLerp(-MathHelper.PiOver4 / 3f, MathUtils.SineOutEasing(lerp));
                drawData.RightArmRotation = drawData.PrevRightArmRot.AngleLerp(MathHelper.PiOver4 / 3f, MathUtils.SineOutEasing(lerp));

                drawData.LeftEarRotation = drawData.PrevLeftEarRot.AngleLerp(-MathHelper.Pi / 24f, MathUtils.SineOutEasing(animationRatio));
                drawData.RightEarRotation = drawData.PrevRightEarRot.AngleLerp(MathHelper.Pi / 24f, MathUtils.SineOutEasing(animationRatio));
            }
            else if (time <= 20f)
            {
                float animationRatio = (time - 10) / 10f;
                drawData.TorsoYOffset = MathHelper.Lerp(6f, 0f, MathUtils.SineInOutEasing(animationRatio));
                if (time == 15)
                    drawData.CurrentLegs = RajahLegs.StandingShort;

                //drawData.LeftEarRotation = drawData.PrevLeftEarRot.AngleLerp(0, MathUtils.SineOutEasing(animationRatio));
                //drawData.RightEarRotation = drawData.PrevRightEarRot.AngleLerp(0, MathUtils.SineOutEasing(animationRatio));
            }
            else
            {
                npc.frameCounter = 0;

                drawData.PrevLeftArmRot = drawData.LeftArmRotation;
                drawData.PrevRightArmRot = drawData.RightArmRotation;

                drawData.PrevLeftEarRot = drawData.LeftEarRotation;
                drawData.PrevRightEarRot = drawData.RightEarRotation;

                drawData.Play<RajahAnimation_Idle>();
            }
        }
    }

    #endregion

    public static class RajahDrawingUtils
    {
        public static Vector2 ModifyOffsetWithNPC(this Vector2 offset, NPC npc)
        {
            SpriteEffects effects = npc.SpriteEffectDirection(true);
            if (effects == SpriteEffects.FlipHorizontally)
                offset.X *= -1;
            return offset.RotatedBy(npc.rotation) * npc.scale;
        }

        public static float ModifyRotationWithNPC(this float rotation, NPC npc)
        {
            SpriteEffects effects = npc.SpriteEffectDirection(true);
            if (effects == SpriteEffects.FlipHorizontally)
                rotation *= -1;
            return rotation;
        }

        public static float GetArmRotation(in RajahDrawData data, NPC npc, bool isRight)
        {
            bool flipped = npc.SpriteEffectDirection(true) == SpriteEffects.FlipHorizontally;
            if (!flipped)
                return isRight ? data.RightArmRotation : data.LeftArmRotation;

            return -(isRight ? data.LeftArmRotation : data.RightArmRotation);
        }

        public static void DrawRajah(this SpriteBatch spriteBatch, IDrawRajah rajah, Vector2 screenPos, Color drawColor)
        {
            SpriteEffects effects = rajah.NPC.SpriteEffectDirection(true);
            float baseRotation = rajah.NPC.rotation;
        
            #region Base Sprite (Testing)
            /*
            Texture2D tex = TextureAssets.Npc[ModContent.NPCType<RajahRabbit>()].Value;
            Vector2 drawPos = rajah.NPC.Center + new Vector2(1, -16) - screenPos;
            Rectangle frame = tex.Frame(4, 8);
            Vector2 origin = frame.Size() * 0.5f;
            spriteBatch.Draw(tex, drawPos, frame, Color.Lime, baseRotation, origin, rajah.NPC.scale, effects, 0);
            */
            #endregion       

            float legOriginYNorm = 0.25f;
            int legFrame = (int)rajah.DrawData.CurrentLegs;
            int legOffset = RajahDrawSystem.LegOffsetsFromGround[legFrame < 0 ? 0 : legFrame];

            int perspectiveFrame = rajah.DrawData.AngledPerspective ? 1 : 0;

            Vector2 legsCenter = rajah.NPC.Bottom - Vector2.UnitY * ((RajahDrawSystem.Leg.Size().Y / 5f * (1f - legOriginYNorm)) - legOffset);
            Vector2 torsoPos = rajah.NPC.Center + new Vector2(1, legOffset + rajah.DrawData.TorsoYOffset - 16);
            legsCenter = torsoPos + (legsCenter - torsoPos).ModifyOffsetWithNPC(rajah.NPC);

            //Texture2D testCircle = ModContent.Request<Texture2D>("AAModClassic/Utilities/Metaballs/BasicCircle").Value;

            Vector2 cloakBackPos = torsoPos - (Vector2.UnitY * 10).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
            Rectangle cloakBackFrame = RajahDrawSystem.Cloak_Back.Frame(2, 1, perspectiveFrame);
            Vector2 cloakBackOrigin = cloakBackFrame.Size() * new Vector2(0.5f, 0.12f);
            spriteBatch.Draw(RajahDrawSystem.Cloak_Back.Value, cloakBackPos, cloakBackFrame, drawColor, baseRotation + rajah.DrawData.CloakRotation, cloakBackOrigin, rajah.NPC.scale, effects, 0);

            DrawLegs(spriteBatch, rajah, legsCenter, screenPos, drawColor, true, perspectiveFrame == 0);

            DrawArms(spriteBatch, rajah, torsoPos, screenPos, drawColor, true, perspectiveFrame == 0);

            Rectangle torsoFrame = RajahDrawSystem.Torso.Frame(2, 1, perspectiveFrame);
            Vector2 torsoDrawPos = torsoPos - screenPos;
            Vector2 torsoOrigin = torsoFrame.Size() * 0.5f;
            spriteBatch.Draw(RajahDrawSystem.Torso.Value, torsoDrawPos, torsoFrame, drawColor, baseRotation, torsoOrigin, rajah.NPC.scale, effects, 0);

            DrawLegs(spriteBatch, rajah, legsCenter, screenPos, drawColor, false, perspectiveFrame == 1);

            DrawArms(spriteBatch, rajah, torsoPos, screenPos, drawColor, false, perspectiveFrame == 1);

            Rectangle cloakFrontFrame = RajahDrawSystem.Cloak_Front.Frame(2, 1, perspectiveFrame);
            Vector2 cloakFrontPos = torsoPos - (Vector2.UnitY * 20).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
            Vector2 cloakFrontOrigin = cloakFrontFrame.Size() * 0.5f;
            spriteBatch.Draw(RajahDrawSystem.Cloak_Front.Value, cloakFrontPos, cloakFrontFrame, drawColor, baseRotation, cloakFrontOrigin, rajah.NPC.scale, effects, 0);

            #region Head
            Vector2 headPos = torsoPos - (Vector2.UnitY * 54).ModifyOffsetWithNPC(rajah.NPC) - screenPos;

            DrawEars(spriteBatch, rajah, headPos, screenPos, drawColor, false);

            Rectangle headFrame = RajahDrawSystem.Head.Frame(2, 3, perspectiveFrame, (int)rajah.DrawData.CurrentFace);
            Vector2 headOrigin = headFrame.Size() * new Vector2(0.5f, 0.58f);
            spriteBatch.Draw(RajahDrawSystem.Head.Value, headPos, headFrame, drawColor, baseRotation + rajah.DrawData.HeadRotation.ModifyRotationWithNPC(rajah.NPC), headOrigin, rajah.NPC.scale, effects, 0);

            DrawEars(spriteBatch, rajah, headPos, screenPos, drawColor, true);
            #endregion
        }

        private static void DrawLegs(SpriteBatch spriteBatch, IDrawRajah rajah, Vector2 legsCenter, Vector2 screenPos, Color drawColor, bool drawLeft, bool drawRight)
        {
            SpriteEffects effects = rajah.NPC.SpriteEffectDirection(true);
            float baseRotation = rajah.NPC.rotation;

            float legOriginYNorm = 0.25f;
            int legFrame = (int)rajah.DrawData.CurrentLegs;
            int perspectiveFrame = rajah.DrawData.AngledPerspective ? 1 : 0;

            if (drawLeft)
            {
                Rectangle legLeftFrame = RajahDrawSystem.Leg.Frame(2, 5, 0, legFrame);
                Vector2 leftLegOrigin = legLeftFrame.Size() * new Vector2(0.5f, legOriginYNorm);
                Vector2 leftLegDrawPos = legsCenter - (Vector2.UnitX * 31).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
                if (rajah.DrawData.AngledPerspective)
                    leftLegDrawPos += new Vector2(8, 0).ModifyOffsetWithNPC(rajah.NPC);
                SpriteEffects leftLegEffect = effects == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                spriteBatch.Draw(RajahDrawSystem.Leg.Value, leftLegDrawPos, legLeftFrame, drawColor, baseRotation + rajah.DrawData.LeftLegRotation.ModifyRotationWithNPC(rajah.NPC), leftLegOrigin, rajah.NPC.scale, leftLegEffect, 0);
            }

            if(drawRight)
            {
                Rectangle legRightFrame = RajahDrawSystem.Leg.Frame(2, 5, perspectiveFrame, legFrame);
                Vector2 rightLegOrigin = legRightFrame.Size() * new Vector2(0.5f, legOriginYNorm);
                Vector2 rightLegDrawPos = legsCenter + (Vector2.UnitX * 33).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
                if (rajah.DrawData.AngledPerspective)
                    rightLegDrawPos += new Vector2(-8, 0).ModifyOffsetWithNPC(rajah.NPC);
                spriteBatch.Draw(RajahDrawSystem.Leg.Value, rightLegDrawPos, legRightFrame, drawColor, baseRotation + rajah.DrawData.RightLegRotation.ModifyRotationWithNPC(rajah.NPC), rightLegOrigin, rajah.NPC.scale, effects, 0);
            }
        }

        private static void DrawArms(SpriteBatch spriteBatch, IDrawRajah rajah, Vector2 torsoPos, Vector2 screenPos, Color drawColor, bool drawLeft, bool drawRight)
        {
            SpriteEffects effects = rajah.NPC.SpriteEffectDirection(true);
            float baseRotation = rajah.NPC.rotation;
            int perspectiveFrame = rajah.DrawData.AngledPerspective ? 1 : 0;

            if (drawLeft)
            {
                Rectangle leftArmFrame = RajahDrawSystem.Arm.Frame(2, 2, 0, effects == SpriteEffects.None ? 1 : 0);
                Vector2 leftArmOrigin = leftArmFrame.Size() * new Vector2(effects == SpriteEffects.FlipHorizontally ? 0.05f : 0.95f, 0.705f);
                Vector2 leftArmDrawPos = torsoPos + new Vector2(-31, -14).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
                if (rajah.DrawData.AngledPerspective)
                    leftArmDrawPos += new Vector2(8, 0).ModifyOffsetWithNPC(rajah.NPC);
                SpriteEffects leftArmEffect = effects == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                float leftRot = GetArmRotation(rajah.DrawData, rajah.NPC, false);
                spriteBatch.Draw(RajahDrawSystem.Arm.Value, leftArmDrawPos, leftArmFrame, drawColor, baseRotation + leftRot.ModifyRotationWithNPC(rajah.NPC), leftArmOrigin, rajah.NPC.scale, leftArmEffect, 0);
            }

            if (drawRight)
            {
                Rectangle rightArmFrame = RajahDrawSystem.Arm.Frame(2, 2, perspectiveFrame, effects == SpriteEffects.None ? 0 : 1);
                Vector2 rightArmOrigin = rightArmFrame.Size() * new Vector2(effects == SpriteEffects.FlipHorizontally ? 0.95f : 0.05f, 0.705f);
                Vector2 rightArmDrawPos = torsoPos + new Vector2(31, -14).ModifyOffsetWithNPC(rajah.NPC) - screenPos;
                if (rajah.DrawData.AngledPerspective)
                    rightArmDrawPos += new Vector2(-10, -4).ModifyOffsetWithNPC(rajah.NPC);
                float rightRot = GetArmRotation(rajah.DrawData, rajah.NPC, true);
                spriteBatch.Draw(RajahDrawSystem.Arm.Value, rightArmDrawPos, rightArmFrame, drawColor, baseRotation + rightRot.ModifyRotationWithNPC(rajah.NPC), rightArmOrigin, rajah.NPC.scale, effects, 0);
            }
        }

        private static void DrawEars(SpriteBatch spriteBatch, IDrawRajah rajah, Vector2 headPos, Vector2 screenPos, Color drawColor, bool overHead)
        {
            SpriteEffects effects = rajah.NPC.SpriteEffectDirection(true);
            float baseRotation = rajah.NPC.rotation + rajah.DrawData.HeadRotation.ModifyRotationWithNPC(rajah.NPC);
            bool angledPerspective = rajah.DrawData.AngledPerspective;

            if (rajah.DrawData.Flying)
            {
                if(!overHead)
                {
                    int helicopterFrameRate = 4;
                    int flyingEarFrame = (rajah.DrawData.FlyingTime / helicopterFrameRate) % 4;
                    Rectangle earFrame = RajahDrawSystem.HelicopterEars.Frame(1, 4, 0, flyingEarFrame);
                    Vector2 earOrigin = new(earFrame.Width / 2f, earFrame.Height + 8f);
                    spriteBatch.Draw(RajahDrawSystem.HelicopterEars.Value, headPos, earFrame, drawColor, baseRotation, earOrigin, rajah.NPC.scale, effects, 0);
                }
            }
            else if(overHead && angledPerspective)
            {
                Rectangle earFrame = RajahDrawSystem.Ears.Frame(3, 1, 2);
                Vector2 earOrigin = new(earFrame.Width / 2f, earFrame.Height + 4f);
                Vector2 earOffset = new Vector2(7, -4).ModifyOffsetWithNPC(rajah.NPC);
                spriteBatch.Draw(RajahDrawSystem.Ears.Value, headPos + earOffset, earFrame, drawColor, baseRotation + rajah.DrawData.RightEarRotation, earOrigin, rajah.NPC.scale, effects, 0);
            }
            else if(!overHead && angledPerspective)
            {
                Rectangle earFrame = RajahDrawSystem.Ears.Frame(3, 1, 1);
                Vector2 earOrigin = new(earFrame.Width / 2f, earFrame.Height + 4f);
                Vector2 earOffset = new Vector2(-9, 0).ModifyOffsetWithNPC(rajah.NPC);
                spriteBatch.Draw(RajahDrawSystem.Ears.Value, headPos + earOffset, earFrame, drawColor, baseRotation + rajah.DrawData.LeftEarRotation, earOrigin, rajah.NPC.scale, effects, 0);
            }
            else if (!overHead && !angledPerspective)
            {
                Rectangle earFrame = RajahDrawSystem.Ears.Frame(3, 1, 0);
                Vector2 earOrigin = new(earFrame.Width / 2f, earFrame.Height + 4f);
                Vector2 earOffset = new Vector2(13, -4).ModifyOffsetWithNPC(rajah.NPC);
                spriteBatch.Draw(RajahDrawSystem.Ears.Value, headPos + earOffset, earFrame, drawColor, baseRotation + rajah.DrawData.RightEarRotation, earOrigin, rajah.NPC.scale, effects, 0);

                earOffset = new Vector2(-13, -4).ModifyOffsetWithNPC(rajah.NPC);
                SpriteEffects leftEarEffect = effects == SpriteEffects.None ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(RajahDrawSystem.Ears.Value, headPos + earOffset, earFrame, drawColor, baseRotation + rajah.DrawData.LeftEarRotation, earOrigin, rajah.NPC.scale, leftEarEffect, 0);
            }
        }
    }
}
