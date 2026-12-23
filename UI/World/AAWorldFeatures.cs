using AAModClassic._Content.Acropolis._PostMoonlord.NPCs.__BossAthenaA.Skies;
using AAModClassic._Content.Inferno._PostMoonlord.NPCs.__BossAkuma;
using AAModClassic._Content.Inferno.World.Biomes;
using AAModClassic._Content.RedMushroom.World.Biomes;
using AAModClassic._Removed.Content.Parthenan.__Hardmode.NPCs.__BossOrthrusX;
using AAModClassic._Removed.Content.Parthenan.__Hardmode.NPCs.__BossRaiderUltima;
using AAModClassic._Removed.Content.Parthenan.__Hardmode.NPCs.__BossRetriever;
using AAModClassic._Removed.Content.Stars;
using AAModClassic._Unreleased.Content.Desert.__Hardmode.NPCs.__BossAnubis;
using AAModClassic._Unreleased.Content.LostKeep._Hardmode.NPCs.__BossBiomiteCore;
using AAModClassic._Unreleased.Content.Parthenan.__Hardmode.NPCs.__BossTechnoTruffle;
using AAModClassic._Unreleased.Content.Parthenan.World.Biomes;
using AAModClassic._Unreleased.Content.SunkenShip._PostMoonLord.NPCs.SoulOfCthulhu;
using AAModClassic._Unreleased.Content.SunkenShip.World.Biomes;
using AAModClassic.Globals;
using AAModClassic.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace AAModClassic.UI.World
{
    public enum AAWorldFeatureCategory
    {
        Generation,
        Bosses,
        Items,
        Visuals,
        Misc
    }

    public static class AAWorldFeatures
    {
        private static readonly List<AAWorldFeature> all = [];
        private static readonly Dictionary<string, AAWorldFeature> byId = [];

        public static IReadOnlyList<AAWorldFeature> All => all;
        public static bool TryGet(string id, out AAWorldFeature feature) => byId.TryGetValue(id, out feature);

        public static IEnumerable<AAWorldFeature> InCategory(AAWorldFeatureCategory category) => all.Where(f => f.Category == category);

        public static LocalizedText GetCategoryTitle(AAWorldFeatureCategory category) => Language.GetText($"{AAWorldFeature.LocalizationPath}.Categories.{category}");

        #region Removed Features
        public static readonly AAWorldFeature AnkhItems = Register("AnkhItems", AAWorldOption.Removed, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature TechnoTruffle = Register("TechnoTruffle", AAWorldOption.Removed, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            if(!unselected)
            {
                Texture2D cloudTexture = StormSky.CloudTex.Value;
                Color cloudColor = StormSky_Clouds.GetAlpha(new Color(160, 100, 180), 0.4f * 0.7f);
                DrawScrollingLayer(sb, cloudTexture, rect, 60f, cloudColor);
            }

            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            float scale = 0.8f;
            Color drawColor = unselected ? Color.Black : Color.Gray;

            Texture2D texture = TextureAssets.Npc[ModContent.NPCType<TechnoTruffle>()].Value;
            Rectangle frame = texture.Frame(1, 17, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 10 % 7);
            Vector2 drawPos = drawCenter + Vector2.UnitY * MathF.Sin(Main.GlobalTimeWrappedHourly * 4f) * 3f;

            Texture2D glowTex = _Unreleased.Content.Parthenan.__Hardmode.NPCs.__BossTechnoTruffle.TechnoTruffle.Glowmask1.Value;
            Texture2D glowTex1 = _Unreleased.Content.Parthenan.__Hardmode.NPCs.__BossTechnoTruffle.TechnoTruffle.Glowmask2.Value;

            Color color = ColorUtils.MulticolorLerp(((int)(Main.GlobalTimeWrappedHourly * 60)) % 100 / 100f, drawColor, drawColor, Color.Violet, drawColor, Color.Violet, drawColor);

            sb.Draw(texture, drawPos, frame, drawColor, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex, drawPos, frame, color, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex1, drawPos, frame, Color.White, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
        });
        public static readonly AAWorldFeature SiegeMechs = Register("SiegeMechs", AAWorldOption.Removed, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            if(!unselected)
            { 
                Texture2D cloudTexture = StormSky.CloudTex.Value;
                Color cloudColor = StormSky_Clouds.GetAlpha(new Color(160, 100, 180), 0.4f * 0.7f);
                DrawScrollingLayer(sb, cloudTexture, rect, 60f, cloudColor);
            }
            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            float scale = 0.6f;
            Color drawColor = unselected ? Color.Black : Color.Gray;

            Texture2D texture = TextureAssets.Npc[ModContent.NPCType<Retriever>()].Value;
            Rectangle frame = texture.Frame(1, 14, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 10 % 4);
            Vector2 npcCenter = drawCenter + new Vector2(-36, -24);
            float rotation = MathHelper.Pi / 12f;

            Texture2D glowTex = Retriever.Glowmask1.Value;
            Texture2D glowTex1 = Retriever.Glowmask2.Value;
            Color glow = ColorUtils.MulticolorLerp(((int)(Main.GlobalTimeWrappedHourly * 60)) % 100 / 100f, drawColor, drawColor, Color.Violet, drawColor, Color.Violet, drawColor);
            sb.Draw(texture, npcCenter, frame, drawColor, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex, npcCenter, frame, glow, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex1, npcCenter, frame, Color.White, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);

            texture = TextureAssets.Npc[ModContent.NPCType<RaiderUltima>()].Value;
            frame = texture.Frame(1, 8, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 8 % 4);
            npcCenter = drawCenter + new Vector2(44, -18);
            rotation = -MathHelper.Pi / 12f;

            glowTex = RaiderUltima.Glowmask1.Value;
            glowTex1 = RaiderUltima.Glowmask2.Value;
            glow = ColorUtils.MulticolorLerp(((int)(Main.GlobalTimeWrappedHourly * 60)) % 100 / 100f, drawColor, drawColor, Color.Violet, drawColor, Color.Violet, drawColor);
            sb.Draw(texture, npcCenter, frame, drawColor, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex, npcCenter, frame, glow, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);
            sb.Draw(glowTex1, npcCenter, frame, Color.White, rotation, frame.Size() * 0.5f, scale, SpriteEffects.None, 0);

            texture = TextureAssets.Npc[ModContent.NPCType<OrthrusXBody>()].Value;
            frame = texture.Frame(1, 12, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 8 % 4);
            npcCenter = drawCenter + Vector2.UnitY * 56;

            sb.Draw(texture, npcCenter, frame, drawColor, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            DrawOrthrusXHead(sb, npcCenter, OrthrusXBody.HeadTex.Value, OrthrusXBody.HeadGlowmaskBlue.Value, npcCenter + (new Vector2(56, -72) * scale), MathHelper.PiOver2, OrthrusXBody.HeadTex.Frame(1, 2), drawColor, scale, false);
            DrawOrthrusXHead(sb, npcCenter, OrthrusXBody.HeadTex.Value, OrthrusXBody.HeadGlowmaskRed.Value, npcCenter + (new Vector2(-56, -72) * scale), MathHelper.PiOver2, OrthrusXBody.HeadTex.Frame(1, 2), drawColor, scale, true);
        });
        public static readonly AAWorldFeature RadiumStarsSky = Register("RadiumStarsSky", AAWorldOption.Removed, AAWorldFeatureCategory.Visuals).WithPortrait((sb, rect, unselected) =>
        {
            if (!unselected)
            {
                sb.Draw(TextureAssets.Background[0].Value, rect, Color.Black);

                PortraitStar[] stars = GetRadiumPortraitStars();
                float time = Main.GlobalTimeWrappedHourly;

                float pad = 24f;
                float wrapWidth = rect.Width + pad * 2f;

                Color starColor = Color.Lerp(Color.Goldenrod, Color.BlueViolet, GetNightAmount());

                for (int i = 0; i < stars.Length; i++)
                {
                    PortraitStar star = stars[i];
                    float parallax = 1f / star.Depth;

                    float baseX = star.XFraction * wrapWidth;
                    float scrollSpeed = parallax * 90f;
                    float scrolled = ((baseX - scrollSpeed * time) % wrapWidth + wrapWidth) % wrapWidth;
                    Vector2 position = new(rect.X - pad + scrolled, rect.Y + star.YFraction * rect.Height);

                    float opacity = (float)Math.Sin(star.AlphaFrequency * time + star.SinOffset) * star.AlphaAmplitude + star.AlphaAmplitude;
                    float invOpacity = (float)Math.Sin(star.AlphaFrequency * time * 5f + star.SinOffset) * 0.1f - 0.1f;
                    opacity = MathHelper.Clamp(opacity, 0f, 1f);

                    Texture2D texture = StarsSky.starTextures[star.TextureIndex].Value;
                    float scale = (parallax * 0.5f + 0.5f) * (opacity * 0.3f + 0.7f);
                    Color color = starColor * (opacity * 0.8f * (1f - invOpacity));

                    sb.Draw(texture, position, null, color, 0f, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
                }
            }

            Texture2D altarTexture = ModContent.Request<Texture2D>("AAModClassic/UI/World/FeaturePreviewAssets/AltarPreview").Value;
            Color drawColor = Color.Black;
            if(!unselected)
                drawColor = Color.Lerp(Main.ColorOfTheSkies, Color.White, 0.5f);
            sb.Draw(altarTexture, rect.Center(), null, drawColor, 0f, altarTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
        });
        #endregion

        #region Unreleased Features
        public static readonly AAWorldFeature BiomeFoliage = Register("BiomeFoliage", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature RedMushroomBiomeGeneration = Register("RedMushroomBiomeGeneration", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation).WithPortrait((sb, rect, unselected) =>
        {
            var bgStyle = ModContent.GetInstance<MushroomSurfaceBgStyle>();
            float closeScale = 1f;
            double parallax = Main.GlobalTimeWrappedHourly;
            float a = 0f;
            float b = 0f;

            int farSlot = bgStyle.ChooseFarTexture();
            int middleSlot = bgStyle.ChooseMiddleTexture();
            int closeSlot = bgStyle.ChooseCloseTexture(ref closeScale, ref parallax, ref a, ref b);

            Texture2D far = TextureAssets.Background[farSlot].Value;
            Texture2D middle = TextureAssets.Background[middleSlot].Value;
            Texture2D close = TextureAssets.Background[closeSlot].Value;

            Color drawColor = unselected ? Color.Black : Main.ColorOfTheSkies;
            float time = Main.GlobalTimeWrappedHourly;

            float baseScale = rect.Height / (float)close.Height;

            if(!unselected)
                sb.Draw(TextureAssets.Background[0].Value, rect, Main.ColorOfTheSkies);

            DrawLayer(sb, rect, far, 18f * time, -rect.Height * 0.14f, baseScale * 0.9f, drawColor);
            DrawLayer(sb, rect, middle, 36f * time, rect.Height * 0.05f, baseScale * 0.95f, drawColor);
            DrawLayer(sb, rect, close, 64f * time, rect.Height * 0.33f, baseScale * Math.Max(closeScale, 0.5f), drawColor);
        });
        public static readonly AAWorldFeature TheParthenan = Register("TheParthenan", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation).WithPortrait((sb, rect, unselected) =>
        {
            float extraBright = 0f;
            if (!unselected)
            {
                Texture2D cloudTexture = StormSky.CloudTex.Value;
                Color cloudColor = StormSky_Clouds.GetAlpha(new Color(160, 100, 180), 0.4f * 0.7f);
                DrawScrollingLayer(sb, cloudTexture, rect, 60f, cloudColor);

                float cycleSeconds = 4f;
                float t = Main.GlobalTimeWrappedHourly;
                int cycle = (int)(t / cycleSeconds);
                int life = 30 - (int)((t % cycleSeconds) * 60f);

                if (life > 0)
                {
                    Texture2D boltTexture = StormSky.BoltTex.Value;
                    Texture2D flashTexture = StormSky.FlashTex.Value;

                    Vector2 slot = (cycle % 3) switch
                    {
                        0 => new Vector2(0f, 0.09f),
                        1 => new Vector2(0.41f, -0.15f),
                        _ => new Vector2(0.8f, 0f),
                    };

                    Texture2D boltTex = (life > 26 && life % 2 == 0) ? flashTexture : boltTexture;
                    Vector2 position = new(rect.X + rect.Width * slot.X, rect.Y + rect.Height * slot.Y);
                    float scale = rect.Height * 0.9f / boltTex.Height;
                    float alpha = life / 30f;
                    extraBright = alpha;

                    sb.Draw(boltTex, position, null, Color.White * alpha, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                }
            }

            Texture2D parthenanTexture = ModContent.Request<Texture2D>("AAModClassic/UI/World/FeaturePreviewAssets/ParthenanPreview").Value;
            float parthenanScale = 0.25f;
            sb.Draw(parthenanTexture, rect.Bottom(), null, unselected ? Color.Black : Color.Lerp(Color.Gray, Color.White, extraBright), 0f, parthenanTexture.Size() * 0.5f, parthenanScale, SpriteEffects.None, 0f);
        });
        public static readonly AAWorldFeature ThePit = Register("ThePit", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature DisableTerrarium = Register("DisableTerrarium", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature LostKeep = Register("LostKeep", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation).WithPortrait((sb, rect, unselected) =>
        {
            Vector2 centered = new(rect.Center.X, rect.Center.Y);
            float scale = 1f;

            if (!unselected)
            {
                Texture2D bgTexture = ModContent.Request<Texture2D>("AAModClassic/UI/World/FeaturePreviewAssets/KeepWallPreview").Value;
                sb.Draw(bgTexture, centered, null, Color.White, 0, bgTexture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            }

            string path = ModContent.GetInstance<BiomiteCore>().Texture;
            Texture2D coreTex = ModContent.Request<Texture2D>(path).Value;
            Rectangle coreFrame = coreTex.Frame(1, 8, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 6 % 8);
            Texture2D shellTex = ModContent.Request<Texture2D>(path + "_Front").Value;
            Rectangle shellFrame = shellTex.Frame(1, 4, 0, 3);
            Texture2D backTex = ModContent.Request<Texture2D>(path + "_Back").Value;
            Color color = unselected ? Color.Black : Color.White;

            sb.Draw(backTex, centered, null, color, 0, backTex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            sb.Draw(coreTex, centered, coreFrame, Main.DiscoColor, 0, coreFrame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            sb.Draw(shellTex, centered, shellFrame, color, 0, shellFrame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        });
        public static readonly AAWorldFeature AnubisRework = Register("AnubisRework", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            if(!unselected)
            {
                Main.instance.LoadBackground(22);
                Main.instance.LoadBackground(208);
                Main.instance.LoadBackground(218);
                Texture2D far = TextureAssets.Background[22].Value;
                Texture2D middle = TextureAssets.Background[208].Value;
                Texture2D close = TextureAssets.Background[218].Value;

                Color bgColor = Main.ColorOfTheSkies;
                float time = Main.GlobalTimeWrappedHourly;

                float baseScale = rect.Height / (float)close.Height;

                sb.Draw(TextureAssets.Background[0].Value, rect, Main.ColorOfTheSkies);

                DrawLayer(sb, rect, far, 12f * time, -rect.Height * 0.14f, baseScale * 0.9f, bgColor);
                DrawLayer(sb, rect, middle, 18f * time, rect.Height * 0.15f, baseScale * 0.95f, bgColor);
                DrawLayer(sb, rect, close, 30f * time, rect.Height * 0.5f, baseScale, bgColor);
            }

            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            float scale = 1f;
            Color drawColor = unselected ? Color.Black : Main.ColorOfTheSkies;

            Texture2D texture = TextureAssets.Npc[ModContent.NPCType<AnubisUnreleased>()].Value;
            Rectangle frame = texture.Frame(1, 4, 0, (int)(Main.GlobalTimeWrappedHourly * 60) / 10 % 4);
            Vector2 drawPos = drawCenter + Vector2.UnitY * (-4 + (MathF.Sin(Main.GlobalTimeWrappedHourly * 3f) * 4f));

            sb.Draw(texture, drawPos, frame, drawColor, 0f, frame.Size() * 0.5f, scale, 0, 0);
            sb.Draw(AnubisUnreleased.Glowmask.Value, drawPos, frame, AAColor.COLOR_WHITEFADE1, 0f, frame.Size() * 0.5f, scale, 0, 0);
        });
        public static readonly AAWorldFeature AthenaAwakenedSky = Register("AthenaAwakenedSky", AAWorldOption.Unreleased, AAWorldFeatureCategory.Visuals).WithPortrait((sb, rect, unselected) =>
        {
            float extraBright = 0f;
            if (!unselected)
            {
                Texture2D fogTexture = AthenaASky.FogTex.Value;
                Color fogColor = AthenaAClouds.GetAlpha(Color.CornflowerBlue, 0.4f);

                DrawScrollingLayer(sb, fogTexture, rect, -60f, fogColor);

                float cycleSeconds = 10f;
                float t = Main.GlobalTimeWrappedHourly;
                int cycle = (int)(t / cycleSeconds);
                int life = 30 - (int)((t % cycleSeconds) * 60f);

                if (life > 0)
                {
                    Texture2D boltTexture = AthenaASky.BoltTex.Value;
                    Texture2D flashTexture = AthenaASky.FlashTex.Value;

                    Vector2 slot = (cycle % 3) switch
                    {
                        0 => new Vector2(0f, 0.09f),
                        1 => new Vector2(0.41f, -0.15f),
                        _ => new Vector2(0.8f, 0f),
                    };

                    Texture2D boltTex = (life > 26 && life % 2 == 0) ? flashTexture : boltTexture;
                    Vector2 position = new(rect.X + rect.Width * slot.X, rect.Y + rect.Height * slot.Y);
                    float scale = rect.Height * 0.9f / boltTex.Height;
                    float alpha = life / 30f;
                    extraBright = alpha;

                    sb.Draw(boltTex, position, null, Color.White * alpha, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                }
            }
            Texture2D acropolisTexture = ModContent.Request<Texture2D>("AAModClassic/UI/World/FeaturePreviewAssets/AcropolisPreview").Value;
            sb.Draw(acropolisTexture, rect.Center(), null, unselected ? Color.Black : Color.Lerp(Color.Gray, Color.White, extraBright), 0f, acropolisTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
        });
        public static readonly AAWorldFeature InfinityZero = Register("InfinityZero", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            Texture2D body = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/Void/_PostMoonLord/NPCs/InfinityZero/InfinityZero_Resprite").Value;
            Texture2D bodyGlow = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/Void/_PostMoonLord/NPCs/InfinityZero/InfinityZero_Resprite_Glow").Value;
            Rectangle frame = body.Frame(1, 4);
            Texture2D eye = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/Void/_PostMoonLord/NPCs/InfinityZero/InfinityZero_Resprite_Eye").Value;

            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            Color drawColor = unselected ? new Color(50, 50, 50) : Color.White;
            float scale = 2f;

            sb.Draw(body, drawCenter + Vector2.UnitY * 130 * scale, null, Color.Black, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            sb.Draw(bodyGlow, drawCenter + Vector2.UnitY * 130 * scale, null, drawColor, 0f, frame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            if (!unselected)
            {
                float maxDist = 8.5f;
                Vector2 eyeOffset = (Main.MouseScreen - drawCenter)  / 48f;
                eyeOffset = eyeOffset.ClampMagnitude(0f, maxDist);
                sb.Draw(eye, drawCenter + eyeOffset, null, Color.White, 0f, eye.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            }
        });
        public static readonly AAWorldFeature SoulOfCthulhu = Register("SoulOfCthulhu", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            Color drawColor = unselected ? Color.Black : Color.Gray;

            if (!unselected)
            {
                Texture2D skyTex = CthulhuSky.CloudTexture.Value;

                float skyScale = 1f;
                sb.Draw(skyTex, drawCenter, null, Color.White * 0.9f, 0f, skyTex.Size() * 0.5f, skyScale, SpriteEffects.None, 0f);

                Color fogColor = CthulhuSky_Clouds.GetAlpha(new Color(130, 130, 130), 0.4f * 0.7f);
                DrawScrollingLayer(sb, skyTex, rect, 60f, fogColor);

                Texture2D Rift = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/SunkenShip/_PostMoonLord/NPCs/SoulOfCthulhu/UDUNFUKED_Rift").Value;
                sb.Draw(Rift, drawCenter, null, AAColor.Cthulhu, Main.GlobalTimeWrappedHourly * 0.5f, Rift.Size() * 0.5f, 1.5f, SpriteEffects.None, 0f);
            }

            Texture2D texture2D13 = TextureAssets.Npc[ModContent.NPCType<UDUNFUKED>()].Value;
            Texture2D WheelTex = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/SunkenShip/_PostMoonLord/NPCs/SoulOfCthulhu/UDUNFUKED_Wheel").Value;
            
            sb.Draw(WheelTex, drawCenter, null, drawColor, MathF.Sin(Main.GlobalTimeWrappedHourly * 0.5f) * MathHelper.TwoPi, WheelTex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
            sb.Draw(texture2D13, drawCenter, null, drawColor, 0f, texture2D13.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
        });
        #endregion

        #region Unofficial Features
        public static readonly AAWorldFeature DialogueOverhaul = Register("DialogueOverhaul", AAWorldOption.Unofficial, AAWorldFeatureCategory.Visuals);
        public static readonly AAWorldFeature LegendscribeOverhaul = Register("LegendscribeOverhaul", AAWorldOption.Unofficial, AAWorldFeatureCategory.Misc, DialogueOverhaul);
        public static readonly AAWorldFeature SunkenShipOverhaul = Register("SunkenShipOverhaul", AAWorldOption.Unofficial, AAWorldFeatureCategory.Generation, SoulOfCthulhu);
        public static readonly AAWorldFeature BossVisualImprovements = Register("BossVisualImprovements", AAWorldOption.Unofficial, AAWorldFeatureCategory.Visuals);
        public static readonly AAWorldFeature BossFightAdjustments = Register("BossFightAdjustments", AAWorldOption.Unofficial, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature BossSummoningImprovements = Register("BossSummoningImprovements", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature CodeMagnetRework = Register("CodeMagnetRework", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature ImprovedGenerationLocations = Register("ImprovedGenerationLocations", AAWorldOption.Unofficial, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature DelayLargeLetterArrival = Register("DelayLargeLetterArrival", AAWorldOption.Unofficial, AAWorldFeatureCategory.Misc);
        public static readonly AAWorldFeature FlailReworks = Register("FlailReworks", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature SummonEquipImprovements = Register("SummonEquipImprovements", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature ImprovedFireProjectiles = Register("ImprovedFireProjectiles", AAWorldOption.Unofficial, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) =>
        {
            var bgStyle = ModContent.GetInstance<InfernoSurfaceBgStyle>();
            float closeScale = 1f;
            double parallax = Main.GlobalTimeWrappedHourly;
            float a = 0f;
            float b = 0f;

            int closeSlot = bgStyle.ChooseCloseTexture(ref closeScale, ref parallax, ref a, ref b);
            Texture2D close = TextureAssets.Background[closeSlot].Value;


            Color bgColor = Color.Black;
            if (!unselected)
                bgColor = Color.Lerp(Main.ColorOfTheSkies, Color.White, 0.5f);
            float time = Main.GlobalTimeWrappedHourly;

            float baseScale = rect.Height / (float)close.Height;

            if (!unselected)
            {
                sb.Draw(TextureAssets.BlackTile.Value, rect, Color.Black);
                sb.Draw(InfernoSky.SkyTex.Value, rect, Color.OrangeRed);

                float night = GetNightAmount();
                if (night > 0f)
                    sb.Draw(TextureAssets.Background[0].Value, rect, Main.ColorOfTheSkies * night);
            }

            DrawLayer(sb, rect, close, -18f * time, rect.Height * 0.75f, baseScale * 1.5f, bgColor);

            Texture2D akuma = TextureAssets.Npc[ModContent.NPCType<AkumaHead>()].Value;
            Rectangle akumaRect = akuma.Frame(1, 3, 0, unselected ? 0 : 2);
            Vector2 drawCenter = rect.Center() + new Vector2(48, -32);
            Color drawColor = Color.Black;
            if (!unselected)
            {
                Color minLight = new(130, 115, 45);
                drawColor = new Color(Math.Max(bgColor.R, minLight.R), Math.Max(bgColor.G, minLight.G), Math.Max(bgColor.B, minLight.B));
            }

            float akumaScale = 0.4f;
            float akumaRot = MathHelper.Lerp(MathHelper.Pi / 2.2f, MathHelper.Pi / 6f, MathF.Sin(Main.GlobalTimeWrappedHourly * 1.5f) / 2f + 0.5f);

            if (!unselected)
            {
                Vector2 mouth = drawCenter + new Vector2(6, akumaRect.Height * 0.5f).RotatedBy(akumaRot) * akumaScale;
                DrawFakeFire(sb, mouth, Vector2.UnitY.RotatedBy(akumaRot), akumaScale);
            }
            sb.Draw(akuma, drawCenter, akumaRect, drawColor, akumaRot, akumaRect.Size() * new Vector2(0.5f, 0.25f), akumaScale, SpriteEffects.FlipVertically, 0f);

        });
        public static readonly AAWorldFeature BalanceAdjustments = Register("BalanceAdjustments", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature ImprovedReadability = Register("ImprovedReadability", AAWorldOption.Unofficial, AAWorldFeatureCategory.Visuals);
        public static readonly AAWorldFeature MiscellaneousFeatures = Register("MiscellaneousFeatures", AAWorldOption.Unofficial, AAWorldFeatureCategory.Misc);
        #endregion

        #region Portrait Draw Utils
        static void DrawFakeFire(SpriteBatch sb, Vector2 origin, Vector2 direction, float uiScale = 1f, int count = 14, float speed = 8f)
        {
            Main.instance.LoadProjectile(ProjectileID.Flames);
            Texture2D tex = TextureAssets.Projectile[ProjectileID.Flames].Value;
            var shift = ModContent.GetInstance<AkumaHead_Breath>().ColorShift;

            const float maxLifetime = 60f, fadeDuration = 12f, totalTime = maxLifetime + fadeDuration;
            float ticks = Main.GlobalTimeWrappedHourly * 60f;
            Rectangle frame = tex.Frame(1, 7, 0, 3);
            float baseAngle = direction.ToRotation();

            for (int i = 0; i < count; i++)
            {
                float t = ticks / totalTime + (float)i / count;
                int cycle = (int)Math.Floor(t);
                float age = (t - cycle) * totalTime;

                UnifiedRandom rand = new(HashCode.Combine(i, cycle));
                Vector2 vel = (baseAngle + rand.NextFloatDirection() * 0.12f).ToRotationVector2() * speed * (0.85f + rand.NextFloat() * 0.3f) * uiScale;
                float rotation = rand.NextFloat() * MathHelper.TwoPi;

                Vector2 center = origin + vel * age;

                float lifetimeProgress = age / totalTime;
                float fadeOut = Utils.Remap(age, maxLifetime, totalTime, 1f, 0f);
                float backwardOffset = Math.Min(age, 20f);
                float scale = Utils.Remap(lifetimeProgress, 0.2f, 0.5f, 0.25f, 1f) * uiScale;
                float step = age > maxLifetime - 10f ? 0.175f : 0.2f;

                for (int layer = 0; layer < 2; layer++)
                {
                    for (float d = 1f; d >= 0f; d -= step)
                    {
                        float alphaFactor = (1f - d) * Utils.Remap(lifetimeProgress, 0f, 0.2f, 0f, 1f);
                        Color drawColor = shift.Evaluate(lifetimeProgress) * alphaFactor;

                        Color altColor = drawColor;
                        altColor.G /= 2;
                        altColor.B /= 2;
                        altColor.A = (byte)Math.Min(drawColor.A + (int)(80f * alphaFactor), 255);

                        float rotSpeed = (1f / step) * (d + 1f);
                        float time = Main.GlobalTimeWrappedHourly;
                        float rotA = rotation + d * MathHelper.PiOver2 + time * rotSpeed * 2f;
                        float rotB = rotation - d * MathHelper.PiOver2 - time * rotSpeed * 2f;

                        Vector2 pos = center - vel * backwardOffset * d;
                        Vector2 origin2 = frame.Size() / 2f;

                        if (layer == 0)
                        {
                            Vector2 off = pos - vel * backwardOffset * step * 0.5f;
                            sb.Draw(tex, off, frame, altColor * fadeOut * 0.25f, rotA + MathHelper.PiOver4, origin2, scale, SpriteEffects.None, 0f);
                            sb.Draw(tex, pos, frame, altColor * fadeOut, rotB, origin2, scale, SpriteEffects.None, 0f);
                        }
                        else
                        {
                            Vector2 off = pos - vel * backwardOffset * step * 0.2f;
                            sb.Draw(tex, off, frame, drawColor * fadeOut * 0.25f, rotA + MathHelper.PiOver2, origin2, scale * 0.75f, SpriteEffects.None, 0f);
                            sb.Draw(tex, pos, frame, drawColor * fadeOut, rotB + MathHelper.PiOver2, origin2, scale * 0.75f, SpriteEffects.None, 0f);
                        }
                    }
                }
            }
        }

        static void DrawOrthrusXHead(SpriteBatch spriteBatch, Vector2 npcCenter, Texture2D headTexture, Texture2D glowMaskTexture, Vector2 drawPos, float drawRot, Rectangle drawFrame, Color drawColor, float scale, bool leftHead)
        {
            Color purple = purple = ColorUtils.MulticolorLerp(((int)(Main.GlobalTimeWrappedHourly * 60)) % 100 / 100f, drawColor, drawColor, Color.Violet, drawColor, Color.Violet, drawColor);

            Vector2 neckOrigin = npcCenter + (new Vector2(leftHead ? -37 : 37, -28) * scale);
            Vector2 connector = drawPos;
            Vector2 dir = neckOrigin.DirectionTo(connector);
            float length = Vector2.Distance(neckOrigin, connector);
            for (int i = 0; i < length; i += (int)MathF.Ceiling((OrthrusXBody.NeckTexture.Value.Height - 10) * scale))
            {
                Vector2 neckPos = neckOrigin + dir * i;
                spriteBatch.Draw(OrthrusXBody.NeckTexture.Value, neckPos, null, drawColor, dir.ToRotation() - MathHelper.PiOver2, OrthrusXBody.NeckTexture.Size() * 0.5f, scale, 0, 0);
            }
            spriteBatch.Draw(headTexture, drawPos, drawFrame, drawColor, drawRot, drawFrame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glowMaskTexture, drawPos, drawFrame, Color.White, drawRot, drawFrame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(OrthrusXBody.HeadGlowmask.Value, drawPos, drawFrame, purple, drawRot, drawFrame.Size() * 0.5f, scale, SpriteEffects.None, 0f);
        }

        #region Celestial Stars Drawing
        private struct PortraitStar
        {
            public float XFraction;
            public float YFraction;
            public float Depth;
            public int TextureIndex;
            public float SinOffset;
            public float AlphaAmplitude;
            public float AlphaFrequency;
        }

        private static PortraitStar[] radiumPortraitStars;

        private static PortraitStar[] GetRadiumPortraitStars()
        {
            if (radiumPortraitStars != null)
                return radiumPortraitStars;

            UnifiedRandom rand = new(1338);
            PortraitStar[] stars = new PortraitStar[10];

            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].XFraction = rand.NextFloat();
                stars[i].YFraction = rand.NextFloat(-0.1f, 1.1f);
                stars[i].Depth = rand.NextFloat() * 8f + 1.5f;
                stars[i].TextureIndex = rand.Next(StarsSky.starTextures.Length);
                stars[i].SinOffset = rand.NextFloat() * 6.28f;
                stars[i].AlphaAmplitude = rand.NextFloat() * 5f;
                stars[i].AlphaFrequency = rand.NextFloat() + 1f;
            }

            Array.Sort(stars, (a, b) => b.Depth.CompareTo(a.Depth));

            radiumPortraitStars = stars;
            return stars;
        }
        #endregion

        private static void DrawLayer(SpriteBatch sb, Rectangle rect, Texture2D texture, double scrollPixels, float yOffset, float scale, Color color)
        {
            if (texture is null || texture.Width <= 0 || texture.Height <= 0)
                return;

            const double overlap = 2.0;

            double tileWidth = texture.Width * (double)scale;
            double drawHeight = texture.Height * (double)scale;
            double stride = Math.Max(1.0, tileWidth - overlap);

            double wrapped = scrollPixels % stride;
            if (wrapped < 0.0)
                wrapped += stride;

            float drawY = (float)Math.Round(rect.Bottom - drawHeight + yOffset);
            double startX = rect.X - wrapped - stride;
            double endX = rect.Right + stride;

            for (double x = startX; x <= endX; x += stride)
            {
                Vector2 pos = new((float)Math.Round(x), drawY);
                sb.Draw(texture, pos, null, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            }
        }

        private static void DrawScrollingLayer(SpriteBatch sb, Texture2D texture, Rectangle rect, float pixelsPerSecond, Color color)
        {
            int w = texture.Width;
            int h = texture.Height;
            int xShift = (int)(Main.GlobalTimeWrappedHourly * pixelsPerSecond) % w;

            for (int x = rect.Left - w; x < rect.Right + w; x += w)
            {
                for (int y = rect.Top - h; y < rect.Bottom + h; y += h)
                {
                    sb.Draw(texture, new Vector2(x - xShift, y), color);
                }
            }
        }

        private static float GetNightAmount(float fadeTicks = 3000f)
        {
            if (Main.dayTime)
                return 0f;

            float nightLength = 32400f;
            float edge = Math.Min((float)Main.time, nightLength - (float)Main.time);
            return MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(edge / fadeTicks, 0f, 1f));
        }
        #endregion

        private static AAWorldFeature Register(string id, AAWorldOption group, AAWorldFeatureCategory category, params AAWorldFeature[] requires)
        {
            var feature = new AAWorldFeature(id, group, category, requires);
            foreach (var req in requires)
                req._dependents.Add(feature);

            all.Add(feature);
            byId[id] = feature;
            return feature;
        }

        public static void AddLegacyGroup(HashSet<string> set, AAWorldOption group)
        {
            foreach (var feature in all)
                if (feature.LegacyGroup == group)
                    set.Add(feature.Id);
        }

        public static HashSet<string> ResolveCreationSelection(IEnumerable<AAWorldOption> groups, IEnumerable<string> customPicks)
        {
            HashSet<string> result = [];
            if (groups.Contains(AAWorldOption.Custom))
            {
                foreach (string id in customPicks)
                    if (TryGet(id, out var feature))
                        feature.SetEnabled(result, true);
            }
            else
            {
                foreach (var group in groups)
                    AddLegacyGroup(result, group);
            }
            return result;
        }
    }

    public sealed class AAWorldFeature
    {
        public const string LocalizationPath = "Mods.AAModClassic.UI.WorldToggles";

        public string Id { get; }

        public AAWorldOption LegacyGroup { get; }

        public AAWorldFeatureCategory Category { get; }

        public IReadOnlyList<AAWorldFeature> Requires { get; }

        public IReadOnlyList<AAWorldFeature> Dependents => _dependents;
        internal readonly List<AAWorldFeature> _dependents = [];

        public LocalizedText Title => Language.GetText($"{LocalizationPath}.{Id}.Title");
        public LocalizedText Description => Language.GetText($"{LocalizationPath}.{Id}.Description");

        public bool IsEnabled => WorldTypeSystem.IsFeatureEnabled(this);

        public IItemDropRuleCondition DropCondition => _dropCondition ??= new AAWorldFeatureCondition(this);
        private IItemDropRuleCondition _dropCondition;

        internal AAWorldFeature(string id, AAWorldOption legacyGroup, AAWorldFeatureCategory category, AAWorldFeature[] requires)
        {
            Id = id;
            LegacyGroup = legacyGroup;
            Category = category;
            Requires = requires;
        }

        public string GetDescription()
        {
            string text = Description.Value;
            if (Requires.Count > 0)
            {
                string names = string.Join(", ", Requires.Select(r => r.Title.Value));
                text += "\n" + Language.GetTextValue($"{LocalizationPath}.Common.RequiresFormat", names);
            }
            return text;
        }
        public Action<SpriteBatch, Rectangle, bool> DrawPortrait { get; private set; }

        public AAWorldFeature WithPortrait(Action<SpriteBatch, Rectangle, bool> draw)
        {
            DrawPortrait = draw;
            return this;
        }

        public AAWorldFeature WithPortrait(string texturePath)
        {
            Asset<Texture2D> asset = null;
            return WithPortrait((spriteBatch, area, unselected) =>
            {
                asset ??= ModContent.Request<Texture2D>(texturePath, AssetRequestMode.ImmediateLoad);
                Texture2D texture = asset.Value;
                float scale = MathF.Min(1f, MathF.Min(area.Width / (float)texture.Width, area.Height / (float)texture.Height));
                spriteBatch.Draw(texture, area.Center.ToVector2(), null, unselected ? Color.Gray : Color.White, 0f,
                    new Vector2(texture.Width, texture.Height) / 2f, scale, SpriteEffects.None, 0f);
            });
        }

        public void SetEnabled(HashSet<string> set, bool enabled)
        {
            if (enabled)
            {
                set.Add(Id);
                foreach (var req in Requires)
                    req.SetEnabled(set, true);
            }
            else
            {
                set.Remove(Id);
                foreach (var dep in _dependents)
                    dep.SetEnabled(set, false);
            }
        }

        public void Toggle(HashSet<string> set) => SetEnabled(set, !set.Contains(Id));

    }

    public sealed class AAWorldFeatureCondition(AAWorldFeature feature) : IItemDropRuleCondition, IProvideItemConditionDescription
    {
        public AAWorldFeature Feature => feature;
        public bool CanDrop(DropAttemptInfo info) => feature.IsEnabled;
        public bool CanShowItemDropInUI() => feature.IsEnabled;
        public string GetConditionDescription() => null;
    }
}