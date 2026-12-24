using AAModClassic._Content.Chaos._PostMoonlord.Items._BossShenDoragon.BossStandard;
using AAModClassic._Content.Inferno._PostMoonlord.Items._BossAkuma.BossStandard;
using AAModClassic._Content.Mire._PostMoonlord.NPCs.__BossYamata;
using AAModClassic._Content.Void._PostMoonlord.Items._BossZero.BossStandard;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using static Terraria.UI.UIElement;

namespace AAModClassic.UI.World
{
    public enum AAWorldOption
    {
        Removed,
        Unreleased,
        Unofficial,
        Custom
    }

    public class WorldTypeSystem : ModSystem
    {
        private static readonly HashSet<AAWorldOption> selectedWorldTypes = []; 
        private static readonly HashSet<string> enabledOptions = [];
        private static HashSet<string> customPicks;
        internal static bool IsFeatureEnabled(AAWorldFeature f) => enabledOptions.Contains(f.Id) && f.Requires.All(IsFeatureEnabled);

        //public static bool IsWorldOptionEnabled(string id) => AAWorldFeatures.TryGet(id, out var f) && IsFeatureEnabled(f);
        public static bool IsWorldOptionEnabled(AAWorldOption option) => true;

        private static ModGroupOptionButton<AAWorldOption>[] _aaWorldTypeButtons;

        public override void Load()
        {
            On_UIWorldCreation.BuildPage += ModifyWorldGenMenu;
            On_UIWorldCreation.FinishCreatingWorld += CommitCreationSelection;
        }

        public override void SaveWorldData(TagCompound tag) => tag["EnabledOptions"] = enabledOptions.ToList();

        public override void LoadWorldData(TagCompound tag)
        {
            enabledOptions.Clear();

            //Don't fuck over old worlds
            if (tag.GetBool("RemovedContentEnabled")) 
                AAWorldFeatures.AddLegacyGroup(enabledOptions, AAWorldOption.Removed);
            if (tag.GetBool("UnreleasedContentEnabled")) 
                AAWorldFeatures.AddLegacyGroup(enabledOptions, AAWorldOption.Unreleased);
            if (tag.GetBool("UnofficialContentEnabled")) 
            { 
                AAWorldFeatures.AddLegacyGroup(enabledOptions, AAWorldOption.Unofficial);
                enabledOptions.Remove("DisableTerrarium");
            }

            if (tag.TryGet<IList<string>>("EnabledOptions", out var list))
            {
                foreach (var option in list)
                    enabledOptions.Add(option);
            }
        }

        private void ModifyWorldGenMenu(On_UIWorldCreation.orig_BuildPage orig, UIWorldCreation self)
        {
            orig(self);

            customPicks = null;

            UIElement baseElement = self.Children.First();
            UIElement[] baseChildren = baseElement.Children.ToArray();
            UIPanel worldGenPanel = (UIPanel)baseChildren[0];

            selectedWorldTypes.Clear();
            selectedWorldTypes.Add(AAWorldOption.Removed);
            selectedWorldTypes.Add(AAWorldOption.Unreleased);
            selectedWorldTypes.Add(AAWorldOption.Unofficial);

            UITextPanel<LocalizedText> backButton = (UITextPanel<LocalizedText>)baseChildren[1];
            UITextPanel<LocalizedText> createButton = (UITextPanel<LocalizedText>)baseChildren[2];
            UIElement infoRack = worldGenPanel.Children.First().Children.First();
            UIText optionDesc = (UIText)infoRack.Children.First(e => e is UISlicedImage).Children.First();

            float defaultPanelHeight = worldGenPanel.Height.Pixels;//298f;
            float defaultButtonTop = -45;
            worldGenPanel.Height = worldGenPanel.MaxHeight = StyleDimension.FromPixels(defaultPanelHeight + 48);
            backButton.Top = StyleDimension.FromPixels(defaultButtonTop + 48);
            createButton.Top = StyleDimension.FromPixels(defaultButtonTop + 48);

            UIHorizontalSeparator element = new()
            {
                Width = StyleDimension.FromPercent(1f),
                Top = StyleDimension.FromPixels(worldGenPanel.Height.Pixels - 20f - 48f),
                Color = Color.Lerp(Color.White, new Color(63, 65, 151, 255), 0.85f) * 0.9f
            };

            infoRack.Append(element);

            AddAAWorldOptions(self, optionDesc, infoRack, worldGenPanel.Height.Pixels - 20f - 48f - 40, ClickAAWorldTypeOption, "AAWorldType", 1f);
        }
            AddAAWorldOptions(self, optionDesc, infoRack, worldGenPanel.Height.Pixels - 20f - 48f - 40, ClickAAWorldTypeOption, "AAWorldType", 1f);
        }

        private static void AddAAWorldOptions(UIWorldCreation worldCreation, UIText desc, UIElement container, float accumualtedHeight, MouseEvent clickEvent, string tagGroup, float usableWidthPercent)
        {
            AAWorldOption[] options = [
                AAWorldOption.Removed,
                AAWorldOption.Unreleased,
                AAWorldOption.Unofficial,
                AAWorldOption.Custom
            ];

            LocalizedText[] titles = [
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Removed.Title"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Unreleased.Title"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Unofficial.Title"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Custom.Title")
            ];

            LocalizedText[] descriptions = [
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Removed.Description"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Unreleased.Description"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Unofficial.Description"),
                Language.GetText("Mods.AAModClassic.UI.WorldToggles.Common.Custom.Description")
            ];

            Color[] textColors = [
                Color.Violet,
                new Color(255, 60, 60),
                Color.Goldenrod,
                Color.LimeGreen
            ];

            string texturePath = "AAModClassic/UI/World/WorldToggleIcon_";
            string[] texturePathes = [
                texturePath + "Removed",
                texturePath + "Unreleased",
                texturePath + "Unofficial",
                "AAModClassic/_Content/Terrarium/World/Biomes/TerrariumBiome_Icon",
            ];

            ModGroupOptionButton<AAWorldOption>[] buttons = new ModGroupOptionButton<AAWorldOption>[options.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                ModGroupOptionButton<AAWorldOption> groupOptionButton = new(options[i], titles[i], descriptions[i], textColors[i], texturePathes[i], 1f, 1f, i == 1 ? 26f : 20f, new Vector2(15f, 0f), 1f)
                {
                    Width = StyleDimension.FromPixelsAndPercent(-1 * (buttons.Length - 1), 1f / (float)buttons.Length * usableWidthPercent),
                    Left = StyleDimension.FromPercent(1f - usableWidthPercent),
                    HAlign = (float)i / (buttons.Length - 1)
                };
                groupOptionButton.Top.Set(accumualtedHeight, 0f);
                groupOptionButton.OnLeftMouseDown += clickEvent;
                groupOptionButton.OnMouseOver += (_, _) => desc.SetText(groupOptionButton.Description);
                groupOptionButton.OnMouseOut += worldCreation.ClearOptionDescription;
                groupOptionButton.SetSnapPoint(tagGroup, i);
                groupOptionButton.SetCurrentOptions(selectedWorldTypes);
                container.Append(groupOptionButton);
                buttons[i] = groupOptionButton;
            }

            _aaWorldTypeButtons = buttons;
        }

        private void ClickAAWorldTypeOption(UIMouseEvent evt, UIElement listeningElement)
        {
            var option = ((ModGroupOptionButton<AAWorldOption>)listeningElement).OptionValue;

            if (option == AAWorldOption.Custom)
            {
                OpenCustomMenu();
                return;
            }

            selectedWorldTypes.Remove(AAWorldOption.Custom);
            customPicks = null;

            if (!selectedWorldTypes.Remove(option))
                selectedWorldTypes.Add(option);

            RefreshButtons();
        }

        private static void OpenCustomMenu()
        {
            HashSet<string> start = customPicks ?? AAWorldFeatures.ResolveCreationSelection(selectedWorldTypes, []);
            Main.MenuUI.SetState(new UIWorldFeatureSelect(Main.MenuUI.CurrentState, start, picks =>
            {
                customPicks = picks;
                selectedWorldTypes.Clear();
                selectedWorldTypes.Add(AAWorldOption.Custom);
                RefreshButtons();
            }));
        }

        private static void RefreshButtons()
        {
            foreach (var button in _aaWorldTypeButtons)
                button.SetCurrentOptions(selectedWorldTypes);
        }

        private static void CommitCreationSelection(On_UIWorldCreation.orig_FinishCreatingWorld orig, UIWorldCreation self)
        {
            enabledOptions.Clear();
            enabledOptions.UnionWith(AAWorldFeatures.ResolveCreationSelection(selectedWorldTypes, customPicks ?? []));
            orig(self);
        }
    }

    public class ModGroupOptionButton<T> : UIElement, IGroupOptionButton
    {
        private HashSet<T> _currentOptions;
        private readonly Asset<Texture2D> _BasePanelTexture;
        private readonly Asset<Texture2D> _selectedBorderTexture;
        private readonly Asset<Texture2D> _hoveredBorderTexture;
        private readonly Asset<Texture2D> _iconTexture;
        private readonly T _myOption;
        private Color _color;
        private Color _borderColor;
        public float FadeFromBlack = 1f;
        private float _whiteLerp = 0.7f;
        private float _opacity = 0.7f;
        private Vector2 _iconOffset = Vector2.Zero;
        private bool _hovered;
        private bool _soundedHover;
        public bool ShowHighlightWhenSelected = true;
        private bool _UseOverrideColors;
        private Color _overrideUnpickedColor = Color.White;
        private Color _overridePickedColor = Color.White;
        private float _overrideOpacityPicked;
        private float _overrideOpacityUnpicked;
        public readonly LocalizedText Description;
        private UIText _title;
        private float _iconScale;

        public T OptionValue => _myOption;

        public bool IsSelected
        {
            get
            {
                if (_currentOptions != null)
                    return _currentOptions.Contains(_myOption);

                return false;
            }
        }

        public ModGroupOptionButton(T option, LocalizedText title, LocalizedText description, Color textColor, string iconTexturePath, float textSize = 1f, float titleAlignmentX = 0.5f, float titleWidthReduction = 10f, Vector2? iconOffset = null, float iconScale = 1f)
        {
            _iconOffset = iconOffset ?? Vector2.Zero;
            _borderColor = Color.White;
            _currentOptions = [];
            _myOption = option;
            Description = description;
            Width = StyleDimension.FromPixels(44f);
            Height = StyleDimension.FromPixels(34f);
            _BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale");
            _selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight");
            _hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder");
            if (iconTexturePath != null)
                _iconTexture = ModContent.Request<Texture2D>(iconTexturePath);
            _iconScale = iconScale;

            _color = Colors.InventoryDefaultColor;
            if (title != null)
            {
                UIText uIText = new(title, textSize)
                {
                    HAlign = titleAlignmentX,
                    VAlign = 0.5f,
                    Width = StyleDimension.FromPixelsAndPercent(0f - titleWidthReduction, 1f),
                    Top = StyleDimension.FromPixels(0f),
                    TextColor = textColor
                };
                Append(uIText);
                _title = uIText;
            }
        }

        public void SetText(LocalizedText text, float textSize, Color color)
        {
            if (_title != null)
                _title.Remove();

            UIText uIText = new UIText(text, textSize)
            {
                HAlign = 0.5f,
                VAlign = 0.5f,
                Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
                Top = StyleDimension.FromPixels(0f)
            };

            uIText.TextColor = color;
            Append(uIText);
            _title = uIText;
        }

        public void SetCurrentOptions(HashSet<T> options)
        {
            _currentOptions = options;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (_hovered)
            {
                if (!_soundedHover)
                    SoundEngine.PlaySound(SoundID.MenuTick);

                _soundedHover = true;
            }
            else
            {
                _soundedHover = false;
            }

            CalculatedStyle dimensions = GetDimensions();
            Color color = _color;
            float num = _opacity;
            bool isSelected = IsSelected;
            if (_UseOverrideColors)
            {
                color = (isSelected ? _overridePickedColor : _overrideUnpickedColor);
                num = (isSelected ? _overrideOpacityPicked : _overrideOpacityUnpicked);
            }

            Utils.DrawSplicedPanel(spriteBatch, _BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.Lerp(Color.Black, color, FadeFromBlack) * num);
            if (isSelected && ShowHighlightWhenSelected)
                Utils.DrawSplicedPanel(spriteBatch, _selectedBorderTexture.Value, (int)dimensions.X + 7, (int)dimensions.Y + 7, (int)dimensions.Width - 14, (int)dimensions.Height - 14, 10, 10, 10, 10, Color.Lerp(color, Color.White, _whiteLerp) * num);

            if (_hovered)
                Utils.DrawSplicedPanel(spriteBatch, _hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, _borderColor);

            if (_iconTexture != null)
            {
                Color color2 = Color.White;
                if (!_hovered && !isSelected)
                    color2 = Color.Lerp(color, Color.White, _whiteLerp) * num;

                spriteBatch.Draw(_iconTexture.Value, dimensions.ToRectangle().Left() + _iconOffset, null, color2, 0f, _iconTexture.Size() * 0.5f, _iconScale, 0, 0);
            }
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            base.LeftMouseDown(evt);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
            _hovered = true;
        }

        public override void MouseOut(UIMouseEvent evt)
        {
            base.MouseOut(evt);
            _hovered = false;
        }

        public void SetColor(Color color, float opacity)
        {
            _color = color;
            _opacity = opacity;
        }

        public void SetColorsBasedOnSelectionState(Color pickedColor, Color unpickedColor, float opacityPicked, float opacityNotPicked)
        {
            _UseOverrideColors = true;
            _overridePickedColor = pickedColor;
            _overrideUnpickedColor = unpickedColor;
            _overrideOpacityPicked = opacityPicked;
            _overrideOpacityUnpicked = opacityNotPicked;
        }

        public void SetBorderColor(Color color)
        {
            _borderColor = color;
        }
    }
}
