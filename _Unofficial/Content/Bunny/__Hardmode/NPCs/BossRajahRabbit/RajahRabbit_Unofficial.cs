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
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public class RajahRabbit_Unofficial : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            this.HideFromBestiary();
        }

        float darkening = 0f;
        int FrameX = 0;
        public enum UnofficialRajahState
        {
            Spawn
        }
        public UnofficialRajahState MyState { get => (UnofficialRajahState)NPC.ai[3]; set => NPC.ai[3] = (float)value; }
        public ref float Time => ref NPC.ai[2];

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
                        FrameX = 4;

                        float moveLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 60f, 0f, 1f));
                        float effectLerp = MathUtils.SineInOutEasing(MathHelper.Clamp(Time / 120f, 0f, 1f));
                        VignetteSystem.SetVignette(effectLerp, NPC.Center);
                        CameraSystem.InterpolateCamera(NPC.Center, moveLerp);
                        CameraSystem.Zoom = effectLerp * 1.5f;

                        if(Time == 0)
                            CameraSystem.StartRampingScreenShake(NPC.Center, Vector2.UnitX, 0.75f, 1.25f, 6f, 270);

                        if (Time == 160)
                            SoundEngine.PlaySound(NPC.DeathSound, NPC.Center);
                    }
                    else if(Time == 180)
                    {
                        FrameX = 2;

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
                        NPC.Transform(ModContent.NPCType<RajahRabbit>());
                        return;
                    }
                    break;
            }
            Time++;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            int rajahFrameWidth = TextureAssets.Npc[NPC.type].Width() / 5;
            NPC.frame.Width = rajahFrameWidth;
            int newFrameX = FrameX * rajahFrameWidth;
            if (newFrameX != NPC.frame.X)
            {
                NPC.frame.Y = 0;
                NPC.frameCounter = 0;
            }
            else if (NPC.frameCounter > 7)
            {
                NPC.frame.Y += frameHeight;
                NPC.frameCounter = 0;

                if (FrameX == 4 || NPC.frame.Y > frameHeight * 2)
                    NPC.frame.Y = 0;
            }

            NPC.frame.X = newFrameX;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            Rectangle frame = NPC.frame;
            Vector2 origin = frame.Size() * 0.5f;
            spriteBatch.Draw(tex, drawPos, frame, drawColor.Darken(darkening), NPC.rotation, origin, NPC.scale, NPC.SpriteEffectDirection(true), 0);
            return false;
        }
    }
}
