using Microsoft.Xna.Framework;
using System;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace AAModClassic.Effects
{
    public class VignetteSystem : ModSystem
    {
        private static float CurrentVignetteStrength = 0f;
        private static bool VignetteSetThisFrame = false;
        private static Vector2 VignetteSource = Vector2.Zero;
        private static bool UseWorldSource = false;
        private static int VignetteTimer = 0;

        public static void SetVignette(float intensity)
        {
            if (!VignetteSetThisFrame || intensity > CurrentVignetteStrength)
            {
                CurrentVignetteStrength = intensity;
                VignetteSource = Vector2.Zero;
                UseWorldSource = false;
            }

            VignetteSetThisFrame = true;
        }

        public static void SetVignette(float intensity, Vector2 worldSource)
        {
            if (!VignetteSetThisFrame || intensity > CurrentVignetteStrength)
            {
                CurrentVignetteStrength = intensity;
                VignetteSource = worldSource;
                UseWorldSource = true;
            }

            VignetteSetThisFrame = true;
        }

        public override void PostDrawTiles()
        {
            if (Main.dedServ || Main.gamePaused)
                return;

            var filter = Filters.Scene["AAModClassic:Vignette"];
            if (filter == null || !filter.IsLoaded)
                return;

            if (CurrentVignetteStrength == 0f)
            {
                if (filter.IsActive())
                    Filters.Scene.Deactivate("AAModClassic:Vignette");
                return;
            }

            if (!VignetteSetThisFrame)
            {
                CurrentVignetteStrength *= 0.96f;
                filter.GetShader().UseIntensity(CurrentVignetteStrength);

                if (CurrentVignetteStrength < 0.01f)
                {
                    CurrentVignetteStrength = 0f;
                    VignetteTimer = 0;
                    VignetteSource = Vector2.Zero;
                    UseWorldSource = false;
                    filter.GetShader().UseIntensity(0f);
                    if (filter.IsActive())
                        Filters.Scene.Deactivate("AAModClassic:Vignette");
                }
                return;
            }

            if (!filter.IsActive())
                Filters.Scene.Activate("AAModClassic:Vignette");

            float distanceScaleFactor = 1f;
            Vector2 targetUV = new(0.5f, 0.5f);

            if (UseWorldSource)
            {
                float distSQ = Main.LocalPlayer.DistanceSQ(VignetteSource);
                if (distSQ > 592900f) // 770^2
                    distanceScaleFactor = 1f / (1f + (((float)Math.Sqrt(distSQ) - 770f) / 32f));

                targetUV = Vector2.Transform(VignetteSource - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.ScreenSize.ToVector2();
            }

            float pulse = (float)Math.Cos(VignetteTimer * MathHelper.TwoPi / 30f) * 0.5f + 0.5f;
            float finalIntensity = (CurrentVignetteStrength + (pulse * 0.075f * CurrentVignetteStrength)) * distanceScaleFactor;

            filter.GetShader().UseIntensity(finalIntensity);
            filter.GetShader().UseColor(Color.Black);
            filter.GetShader().UseDirection(targetUV);

            VignetteTimer++;
            VignetteSetThisFrame = false;
        }
    }
}