using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.UI;

namespace AAModClassic.UI.Core
{
    public class UIInputTextField(string hintText) : UIElement
    {
        public delegate void EventHandler(object sender, EventArgs e);
        public event EventHandler OnTextChange;

        private readonly string _hintText = hintText;
        private string _currentString = string.Empty;
        private int _blinkCounter;
        private bool _clearedInput;

        public Color TextColor = Color.White;
        public Color HintColor = new(120, 120, 120);
        public float TextScale = 1f;
        public int MaxLength = 40;

        public string Text
        {
            get => _currentString;
            set
            {
                value ??= string.Empty;
                if (value.Length > MaxLength)
                    value = value[..MaxLength];

                if (_currentString != value)
                {
                    _currentString = value;
                    OnTextChange?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();

            PlayerInput.WritingText = true;
            Main.instance.HandleIME();
            if (!_clearedInput)
            {
                _clearedInput = true;
                Main.clrInput();
            }
            Text = Main.GetInputText(_currentString);
            Main.instance.DrawWindowsIMEPanel(new Vector2(dimensions.X, dimensions.ToRectangle().Bottom + 32f));

            DynamicSpriteFont font = FontAssets.MouseText.Value;
            Vector2 position = new(dimensions.X, dimensions.Y + dimensions.Height / 2f);

            if (_currentString.Length == 0)
            {
                Utils.DrawBorderString(spriteBatch, _hintText, position, HintColor, TextScale, 0f, 0.5f);
                return;
            }

            string visible = _currentString;
            float maxWidth = dimensions.Width - 6f;
            while (visible.Length > 0 && font.MeasureString(visible).X * TextScale > maxWidth)
                visible = visible[1..];

            Utils.DrawBorderString(spriteBatch, visible, position, TextColor, TextScale, 0f, 0.5f);

            if (++_blinkCounter / 20 % 2 == 0)
            {
                float width = font.MeasureString(visible).X * TextScale;
                Utils.DrawBorderString(spriteBatch, "|", position + new Vector2(width - 2f, 0f), TextColor, TextScale, 0f, 0.5f);
            }
        }

        public override void OnDeactivate()
        {
            PlayerInput.WritingText = false;
            _clearedInput = false;
        }
    }
}