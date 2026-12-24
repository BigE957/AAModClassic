using AAModClassic.UI.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace AAModClassic.UI.World
{
    public class UIWorldFeatureSelect(UIState returnState, IEnumerable<string> initiallyEnabled, Action<HashSet<string>> onSave) : UIState
    {
        private static readonly Color ButtonIdle = new Color(63, 82, 151) * 0.7f;
        private static readonly Color ButtonHover = new(73, 94, 171);
        private const float ListTop = 40f;

        private readonly UIState _returnState = returnState;
        private readonly HashSet<string> _working = initiallyEnabled.ToHashSet();
        private readonly Action<HashSet<string>> _onSave = onSave;

        private UIList _list;
        private UIScrollbar _scrollBar;
        private UIInputTextField _searchBox;
        private readonly Dictionary<AAWorldFeatureCategory, UIToggleImage> _filterButtons = [];

        public override void OnInitialize()
        {
            UIElement baseElement = new()
            {
                Width = StyleDimension.FromPixels(600f),
                MaxWidth = StyleDimension.FromPercent(1f),
                Top = StyleDimension.FromPixels(220f),
                Height = StyleDimension.FromPixelsAndPercent(-220f, 1f),
                HAlign = 0.5f
            };
            Append(baseElement);

            UIPanel panel = new()
            {
                Width = StyleDimension.FromPercent(1f),
                Height = StyleDimension.FromPixelsAndPercent(-110f, 1f),
                BackgroundColor = new Color(33, 43, 79) * 0.8f
            };
            panel.SetPadding(10f);
            baseElement.Append(panel);

            #region Search Box
            UIPanel searchBackground = new()
            {
                HAlign = 1f,
                Width = StyleDimension.FromPixels(180f),
                Height = StyleDimension.FromPixels(32f)
            };
            searchBackground.SetPadding(0f);
            searchBackground.OnRightClick += (_, _) => ClearSearch();
            panel.Append(searchBackground);

            _searchBox = new UIInputTextField(Language.GetTextValue("tModLoader.ModsTypeToSearch"))
            {
                Left = StyleDimension.FromPixels(8f),
                Width = StyleDimension.FromPixelsAndPercent(-8f - 28f, 1f),
                Height = StyleDimension.FromPercent(1f)
            };
            _searchBox.OnTextChange += (_, _) => RebuildList();
            searchBackground.Append(_searchBox);

            UIImageButton clearSearchButton = new(Main.Assets.Request<Texture2D>("Images/UI/SearchCancel"))
            {
                HAlign = 1f,
                VAlign = 0.5f,
                Left = new StyleDimension(-2f, 0f)
            };
            clearSearchButton.OnLeftClick += (_, _) => ClearSearch();
            searchBackground.Append(clearSearchButton);
            #endregion

            #region Category Filters
            UIElement filterRow = new()
            {
                Width = StyleDimension.FromPixelsAndPercent(-190f, 1f),
                Height = StyleDimension.FromPixels(32f)
            };
            panel.Append(filterRow);

            Asset<Texture2D> achievementCategories = Main.Assets.Request<Texture2D>("Images/UI/Achievement_Categories", AssetRequestMode.ImmediateLoad);
            int x = 8;
            foreach (AAWorldFeatureCategory category in Enum.GetValues<AAWorldFeatureCategory>())
            {
                (Asset<Texture2D> texture, int frame) = GetFilterIcon(category, achievementCategories);
                UIToggleImage button = new(texture, 32, 32, new Point(34 * frame, 0), new Point(34 * frame, 34));
                button.Left.Set(x, 0f);
                button.SetState(true);
                button.OnLeftClick += FilterList;
                filterRow.Append(button);
                _filterButtons[category] = button;
                x += 36;
            }
            #endregion

            _list = new UIList
            {
                Top = StyleDimension.FromPixels(ListTop),
                Width = StyleDimension.FromPixelsAndPercent(-25f, 1f),
                Height = StyleDimension.FromPixelsAndPercent(-ListTop, 1f),
                ListPadding = 8f
            };
            panel.Append(_list);

            _scrollBar = new UIScrollbar
            {
                Top = StyleDimension.FromPixels(ListTop),
                Height = StyleDimension.FromPixelsAndPercent(-ListTop, 1f),
                HAlign = 1f
            };
            panel.Append(_scrollBar);
            _list.SetScrollbar(_scrollBar);

            RebuildList();

            #region Cancel Button
            UITextPanel<LocalizedText> cancelButton = new(Language.GetText($"{AAWorldFeature.LocalizationPath}.Common.Cancel"), 0.7f, true)
            {
                Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
                Height = StyleDimension.FromPixels(50f),
                VAlign = 1f,
                HAlign = 0f,
                Top = StyleDimension.FromPixels(-45f),
                BackgroundColor = ButtonIdle
            };
            cancelButton.OnMouseOver += (_, _) =>
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                cancelButton.BackgroundColor = ButtonHover;
                cancelButton.BorderColor = Color.Gold;
            };
            cancelButton.OnMouseOut += (_, _) =>
            {
                cancelButton.BackgroundColor = ButtonIdle;
                cancelButton.BorderColor = Color.Black;
            };
            cancelButton.OnLeftClick += (_, _) =>
            {
                SoundEngine.PlaySound(SoundID.MenuClose);
                Main.MenuUI.SetState(_returnState);
            };
            baseElement.Append(cancelButton);
            #endregion

            #region Save Button
            UITextPanel<LocalizedText> saveButton = new(Language.GetText($"{AAWorldFeature.LocalizationPath}.Common.Save"), 0.7f, true)
            {
                Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
                Height = StyleDimension.FromPixels(50f),
                VAlign = 1f,
                HAlign = 1f,
                Top = StyleDimension.FromPixels(-45f),
                BackgroundColor = ButtonIdle
            };
            saveButton.OnMouseOver += (_, _) =>
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                saveButton.BackgroundColor = ButtonHover;
                saveButton.BorderColor = Color.Gold;
            };
            saveButton.OnMouseOut += (_, _) =>
            {
                saveButton.BackgroundColor = ButtonIdle;
                saveButton.BorderColor = Color.Black;
            };
            saveButton.OnLeftClick += (_, _) =>
            {
                SoundEngine.PlaySound(SoundID.MenuOpen);
                _onSave(_working);
                Main.MenuUI.SetState(_returnState);
            };
            baseElement.Append(saveButton);
            #endregion
        }

        private static (Asset<Texture2D> texture, int frame) GetFilterIcon(AAWorldFeatureCategory category, Asset<Texture2D> achievementCategories) => category switch
        {
            AAWorldFeatureCategory.Bosses => (achievementCategories, 0),
            AAWorldFeatureCategory.Items => (achievementCategories, 1),
            AAWorldFeatureCategory.Generation => (achievementCategories, 2),
            AAWorldFeatureCategory.Visuals => (achievementCategories, 3),
            _ => (UICommon.UIAchievementsMenuIconsTexture, 0)
        };

        private void ClearSearch() => _searchBox.Text = string.Empty;

        private void FilterList(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            RebuildList();
        }

        private void RebuildList()
        {
            if (_list == null)
                return;

            _list.Clear();

            foreach (AAWorldFeatureCategory category in Enum.GetValues<AAWorldFeatureCategory>())
            {
                if (_filterButtons.TryGetValue(category, out UIToggleImage button) && !button.IsOn)
                    continue;

                List<AAWorldFeature> features = AAWorldFeatures.InCategory(category).Where(PassSearchFilter).ToList();
                if (features.Count > 0)
                    _list.Add(new UIWorldFeatureSection(category, features, _working));
            }

            if (_list.Count == 0)
            {
                _list.Add(new UIText(Language.GetText($"{AAWorldFeature.LocalizationPath}.Common.NoResults"))
                {
                    HAlign = 0.5f,
                    Top = StyleDimension.FromPixels(20f)
                });
            }

            _list.Recalculate();
        }

        private bool PassSearchFilter(AAWorldFeature feature)
        {
            string searchText = _searchBox?.Text ?? string.Empty;
            return feature.Title.Value.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) || feature.Description.Value.Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            foreach ((AAWorldFeatureCategory category, UIToggleImage button) in _filterButtons)
            {
                if (!button.IsMouseHovering)
                    continue;

                string text = AAWorldFeatures.GetCategoryTitle(category).Value;
                float width = FontAssets.MouseText.Value.MeasureString(text).X;
                Vector2 position = new Vector2(Main.mouseX, Main.mouseY) + new Vector2(16f);
                if (position.Y > Main.screenHeight - 30)
                    position.Y = Main.screenHeight - 30;
                if (position.X > Main.screenWidth - width - 16f)
                    position.X = Main.screenWidth - width - 16f;

                Utils.DrawBorderStringFourWay(spriteBatch, FontAssets.MouseText.Value, text, position.X, position.Y,
                    new Color(Main.mouseTextColor, Main.mouseTextColor, Main.mouseTextColor, Main.mouseTextColor), Color.Black, Vector2.Zero);
                break;
            }
        }
    }

    public class UIWorldFeatureSection : UIPanel
    {
        private const float Padding = 8f;
        private const float HeaderHeight = 40f;
        private const float EntryGap = 8f;

        public static Color GetCategoryColor(AAWorldFeatureCategory category) => category switch
        {
            AAWorldFeatureCategory.Generation => new Color(60, 170, 90),
            AAWorldFeatureCategory.Bosses => new Color(170, 50, 60),
            AAWorldFeatureCategory.Items => new Color(200, 160, 60),
            AAWorldFeatureCategory.Visuals => new Color(150, 90, 200),
            _ => new Color(110, 160, 190)
        };

        public UIWorldFeatureSection(AAWorldFeatureCategory category, IReadOnlyList<AAWorldFeature> features, HashSet<string> enabled)
        {
            Color color = GetCategoryColor(category);
            BackgroundColor = color * 0.15f;
            BorderColor = color;

            SetPadding(Padding);
            Width = StyleDimension.FromPercent(1f);
            Height = StyleDimension.FromPixels(Padding * 2f + HeaderHeight + features.Count * UIWorldFeatureEntry.EntryHeight + (features.Count - 1) * EntryGap);

            Append(new UIText(AAWorldFeatures.GetCategoryTitle(category), 0.5f, true)
            {
                HAlign = 0.5f,
                TextColor = Color.Lerp(color, Color.White, 0.5f)
            });

            Append(new UIHorizontalSeparator
            {
                Width = StyleDimension.FromPercent(1f),
                Top = StyleDimension.FromPixels(HeaderHeight - 10f),
                Color = Color.Lerp(color, Color.White, 0.3f) * 0.9f
            });

            for (int i = 0; i < features.Count; i++)
            {
                Append(new UIWorldFeatureEntry(features[i], enabled)
                {
                    Top = StyleDimension.FromPixels(HeaderHeight + i * (UIWorldFeatureEntry.EntryHeight + EntryGap))
                });
            }
        }
    }

    public class UIWorldFeatureEntry : UIElement
    {
        public const float ColumnWidth = 150f;
        public const float PortraitSize = 104f;
        public const float TitleGap = 4f;
        public const float TitleBarHeight = 48f;
        public const float ColumnGap = 8f;
        public const float EntryHeight = PortraitSize + TitleGap + TitleBarHeight;

        private static readonly Color TitleOn = new(63, 90, 190);
        private static readonly Color TitleOff = new(30, 33, 60);
        private static readonly Color DescriptionOn = new Color(63, 82, 151) * 0.7f;
        private static readonly Color DescriptionOff = new(24, 27, 48);

        internal readonly AAWorldFeature Feature;
        private readonly HashSet<string> _enabled;
        private readonly UIWorldFeaturePortrait _portrait;
        private readonly UIPanel _titleBar;
        private readonly UIPanel _descriptionPanel;
        private readonly UIText _titleText;
        private readonly UIText _descriptionText;
        private readonly UIImage _featureTypeIcon;
        private bool _wasHovered;

        public UIWorldFeatureEntry(AAWorldFeature feature, HashSet<string> enabled)
        {
            Feature = feature;
            _enabled = enabled;

            Width = StyleDimension.FromPercent(1f);
            Height = StyleDimension.FromPixels(EntryHeight);

            _portrait = new UIWorldFeaturePortrait(feature.DrawPortrait)
            {
                Left = StyleDimension.FromPixels((ColumnWidth - PortraitSize) / 2f),
                Width = StyleDimension.FromPixels(PortraitSize),
                Height = StyleDimension.FromPixels(PortraitSize)
            };
            Append(_portrait);

            _titleBar = new UIPanel
            {
                Top = StyleDimension.FromPixels(PortraitSize + TitleGap),
                Width = StyleDimension.FromPixels(ColumnWidth),
                Height = StyleDimension.FromPixels(TitleBarHeight)
            };
            _titleBar.SetPadding(3f);

            _titleText = new UIText(feature.Title, 0.75f)
            {
                WrappedTextBottomPadding = 0f,
                IsWrapped = true,
                TextOriginY = 0.5f,
                Width = StyleDimension.FromPercent(1f),
                Height = StyleDimension.FromPercent(1f)
            };
            _titleBar.Append(_titleText);
            Append(_titleBar);

            _descriptionPanel = new UIPanel
            {
                Left = StyleDimension.FromPixels(ColumnWidth + ColumnGap),
                Width = StyleDimension.FromPixelsAndPercent(-(ColumnWidth + ColumnGap), 1f),
                Height = StyleDimension.FromPercent(1f),
                OverflowHidden = true
            };
            _descriptionPanel.SetPadding(8f);
            _descriptionText = new UIText(feature.GetDescription(), 0.8f)
            {
                IsWrapped = true,
                Width = StyleDimension.FromPercent(0.9f)
            };
            _descriptionPanel.Append(_descriptionText);
            string path = "AAModClassic/UI/World/WorldToggleIcon_" + Feature.LegacyGroup;
            _featureTypeIcon = new(ModContent.Request<Texture2D>(path))
            {
                VAlign = 0f,
                HAlign = 1f,
            };
            _descriptionPanel.Append(_featureTypeIcon);
            Append(_descriptionPanel);

            OnLeftClick += (_, _) => Feature.Toggle(_enabled);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            bool on = _enabled.Contains(Feature.Id);
            bool hovered = IsMouseHovering;
            Color border = hovered ? Color.Gold : Color.Black;

            _portrait.Unselected = !on;
            _portrait.BorderColor = border;
            _titleBar.BackgroundColor = on ? TitleOn : TitleOff;
            _titleBar.BorderColor = border;
            _descriptionPanel.BackgroundColor = on ? DescriptionOn : DescriptionOff;
            _descriptionPanel.BorderColor = border;
            _titleText.TextColor = on ? Color.White : Color.Gray;
            _descriptionText.TextColor = on ? Color.White : Color.Gray;

            if (hovered && !_wasHovered)
                SoundEngine.PlaySound(SoundID.MenuTick);

            if(_featureTypeIcon.IsMouseHovering)
                Main.instance.MouseText(Feature.LegacyGroup.ToString() + " Feature");

            _wasHovered = hovered;
        }
    }

    public class UIWorldFeaturePortrait : UIPanel
    {
        private readonly PortraitContent _content;

        public bool Unselected
        {
            get => _content.Unselected;
            set => _content.Unselected = value;
        }

        public UIWorldFeaturePortrait(Action<SpriteBatch, Rectangle, bool> draw)
        {
            SetPadding(4f);
            BackgroundColor = new Color(20, 22, 40) * 0.9f;

            UIElement clip = new()
            {
                Width = StyleDimension.FromPercent(1f),
                Height = StyleDimension.FromPercent(1f),
                OverflowHidden = true
            };
            Append(clip);

            _content = new PortraitContent(draw)
            {
                Width = StyleDimension.FromPercent(1f),
                Height = StyleDimension.FromPercent(1f)
            };
            clip.Append(_content);
        }

        private sealed class PortraitContent(Action<SpriteBatch, Rectangle, bool> draw) : UIElement
        {
            private readonly Action<SpriteBatch, Rectangle, bool> _draw = draw;
            public bool Unselected;

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                Rectangle area = GetInnerDimensions().ToRectangle();
                _draw?.Invoke(spriteBatch, area, Unselected);
            }
        }
    }
}