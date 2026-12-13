using AAModClassic._Unreleased.Content.SunkenShip._PostMoonLord.NPCs.SoulOfCthulhu;
using AAModClassic.Globals;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;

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
        public static readonly AAWorldFeature TechnoTruffle = Register("TechnoTruffle", AAWorldOption.Removed, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature SiegeMechs = Register("SiegeMechs", AAWorldOption.Removed, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature RadiumStarsSky = Register("RadiumStarsSky", AAWorldOption.Removed, AAWorldFeatureCategory.Visuals);
        #endregion

        #region Unreleased Features
        public static readonly AAWorldFeature BiomeFoliage = Register("BiomeFoliage", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature RedMushroomBiomeGeneration = Register("RedMushroomBiomeGeneration", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature TheParthenan = Register("TheParthenan", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature ThePit = Register("ThePit", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature DisableTerrarium = Register("DisableTerrarium", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature LostKeep = Register("LostKeep", AAWorldOption.Unreleased, AAWorldFeatureCategory.Generation);
        public static readonly AAWorldFeature AnubisRework = Register("AnubisRework", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature AthenaAwakenedSky = Register("AthenaAwakenedSky", AAWorldOption.Unreleased, AAWorldFeatureCategory.Visuals);
        public static readonly AAWorldFeature InfinityZero = Register("InfinityZero", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature SoulOfCthulhu = Register("SoulOfCthulhu", AAWorldOption.Unreleased, AAWorldFeatureCategory.Bosses).WithPortrait((sb, rect, unselected) => 
        {
            Texture2D texture2D13 = TextureAssets.Npc[ModContent.NPCType<UDUNFUKED>()].Value;
            Texture2D WheelTex = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/SunkenShip/_PostMoonLord/NPCs/SoulOfCthulhu/UDUNFUKED_Wheel").Value;
            Texture2D Rift = ModContent.Request<Texture2D>("AAModClassic/_Unreleased/Content/SunkenShip/_PostMoonLord/NPCs/SoulOfCthulhu/UDUNFUKED_Rift").Value;
            Vector2 drawCenter = new(rect.Center.X, rect.Center.Y);
            Color drawColor = unselected ? Color.Black : Color.Gray;

            if (!unselected)
                Main.spriteBatch.Draw(Rift, drawCenter, null, AAColor.Cthulhu, Main.GlobalTimeWrappedHourly * 0.5f, Rift.Size() * 0.5f, 1.5f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(WheelTex, drawCenter, null, drawColor, Main.GlobalTimeWrappedHourly, WheelTex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(texture2D13, drawCenter, null, drawColor, 0f, texture2D13.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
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
        public static readonly AAWorldFeature ImprovedFireProjectiles = Register("ImprovedFireProjectiles", AAWorldOption.Unofficial, AAWorldFeatureCategory.Bosses);
        public static readonly AAWorldFeature BalanceAdjustments = Register("BalanceAdjustments", AAWorldOption.Unofficial, AAWorldFeatureCategory.Items);
        public static readonly AAWorldFeature ImprovedReadability = Register("ImprovedReadability", AAWorldOption.Unofficial, AAWorldFeatureCategory.Visuals);
        public static readonly AAWorldFeature MiscellaneousFeatures = Register("MiscellaneousFeatures", AAWorldOption.Unofficial, AAWorldFeatureCategory.Misc);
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