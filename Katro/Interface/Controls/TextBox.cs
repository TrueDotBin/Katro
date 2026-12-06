
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Timers;
using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Interface.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that allows the user to input text.
    /// </summary>
    public sealed class TextBox : UIControl
    {
        /// <summary>
        /// The placeholder for this text box (also known as the hint)
        /// </summary>
        public string? Placeholder { get; set; }

        /// <summary>
        /// The text that the user has entered.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// The settings for this text box's label.
        /// </summary>
        public LabelSettings LabelSettings { get; set; }

        /// <summary>
        /// The color of this text box.
        /// </summary>
        public Color Background
        {
            get;
            set
            {
                field = value;
                _states = new(value);
            }
        } = PaletteManager.Current.Background;


        /// <inheritdoc/>
        public override bool CanFocus { get; } = true;

        private const int Padding = 5;

        private Color _currentBg;
        private int _cursor = 0;
        private int _textOffset;
        private Canvas _textCanvas;
        private ColorStates _states;

        public TextBox(FontFamily font, int width, int size = FontSizes.Normal, FontWeight weight = FontWeight.Regular, string? placeholder = null)
        {
            LabelSettings = new(font, weight, size);
            Placeholder = placeholder;
            Width = width;

            var height = FontManager.Measure(string.Empty, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize).Height;
            Height = height;

            var clipWidth = Width - Padding * 2;
            _textCanvas = new Canvas(clipWidth, Height);

            _states = new(Background);
        }

        private void HandleKey(KeyEvent key)
        {
            switch (key.Key)
            {
                case Key.Backspace:
                    if (_cursor > 0)
                    {
                        Text = Text.Remove(_cursor - 1, 1);
                        _cursor--;
                    }

                    break;

                case Key.LeftArrow:
                    if (_cursor > 0)
                        _cursor--;

                    break;

                case Key.RightArrow:
                    if (_cursor < Text.Length)
                        _cursor++;

                    break;

                case Key.Home:
                    _cursor = 0;
                    break;

                case Key.End:
                    _cursor = Text.Length;
                    break;

                default:
                    var c = key.KeyChar;

                    if (char.IsControl(c))
                        break;

                    Text = Text.Insert(_cursor, c.ToString());
                    _cursor++;

                    break;
            }
        }

        private void UpdateTextOffset()
        {
            var beforeCursor = Text[.._cursor];
            var cursorX = FontManager.Measure(beforeCursor, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize).Width;
            var availableWidth = Width - Padding * 2;

            if (cursorX - _textOffset > availableWidth)
                _textOffset = cursorX - availableWidth;

            if (cursorX < _textOffset)
                _textOffset = cursorX;
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            base.Update(x, y);

            CursorManager.State = MouseCursorState.Arrow;
            _currentBg = Background;

            if (!IsFocused)
                _currentBg = _states.Press;

            UpdateTextOffset();
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            var shouldShowPlaceholder = string.IsNullOrEmpty(Text) && !IsFocused;

            canvas.DrawFilledRoundedRectangle(_currentBg, x, y, Width, Height, Radii.TextBox);

            if (shouldShowPlaceholder)
            {
                var placeholderColor = ColorHelper.Darken(LabelSettings.Color, 20);

                FontManager.DrawString(canvas, LabelSettings.Font, Placeholder ?? "", LabelSettings.Weight, placeholderColor,
                    LabelSettings.FontSize, HorizontalAlignment.Left, VerticalAlignment.Center, Bounds);
            }
            else
            {
                _textCanvas.Clear(Color.Transparent);

                var textBounds = new Rectangle(
                    -_textOffset,
                    0,
                    _textCanvas.Width,
                    Height
                );

                FontManager.DrawString(_textCanvas, LabelSettings.Font, Text, LabelSettings.Weight,
                    LabelSettings.Color, LabelSettings.FontSize, HorizontalAlignment.Left, VerticalAlignment.Center, textBounds);

                canvas.DrawCanvas(_textCanvas, x + Padding, y);

                if (IsFocused)
                {
                    var beforeCursor = Text[.._cursor];
                    var cursorX = FontManager.Measure(beforeCursor, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize).Width;

                    canvas.DrawRectangle(
                        LabelSettings.Color, x + Padding + cursorX - _textOffset,
                        y, 1,
                        Height
                    );
                }
            }
        }

        /// <inheritdoc/>
        public override void OnMouseEnter()
        {
            _currentBg = _states.Hover;
            CursorManager.State = MouseCursorState.Arrow;
        }

        /// <inheritdoc/>
        public override void OnKey(KeyEvent info)
            => HandleKey(info);
    }
}
