
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Management;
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
        /// The font to use for this text box.
        /// </summary>
        public FontFamily Font { get; set; }

        /// <summary>
        /// The size of this text box's font.
        /// </summary>
        public int FontSize { get; set; }

        /// <summary>
        /// The weight to use for this text box's font.
        /// </summary>
        public FontWeight Weight { get; set; }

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
        } = PaletteManager.Current.GetColor(ColorRoles.Background);

        /// <summary>
        /// The color of this text box's label.
        /// </summary>
        public Color Foreground { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);

        private const int Padding = 5;

        private bool _isFocused;
        private Color _currentBg;
        private Rectangle _bnds;
        private int _cursor = 0;
        private int _textOffset;
        private Canvas _textCanvas;
        private ColorStates _states;

        public TextBox(FontFamily font, int width, int size = 16, FontWeight weight = FontWeight.Regular, string? placeholder = null)
        {
            Font = font;
            FontSize = size;
            Weight = weight;
            Placeholder = placeholder;
            Width = width;
            Height = Font.Fonts[Weight].GetLineHeight(size);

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

                case Key.Enter:
                    _isFocused = false;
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
            var cursorX = FontManager.Measure(beforeCursor, Font, Weight, FontSize).Width;
            var availableWidth = Width - Padding * 2;

            if (cursorX - _textOffset > availableWidth)
                _textOffset = cursorX - availableWidth;

            if (cursorX < _textOffset)
                _textOffset = cursorX;
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            _bnds = new(x, y, Width, Height);
            _currentBg = Background;

            if (!_isFocused)
                _currentBg = _states.Press;

            if (MouseButtonManager.LeftButton.Pressed)
                _isFocused = MouseCollisionManager.IsColliding(_bnds);

            if (MouseCollisionManager.IsColliding(_bnds))
            {
                CursorManager.State = MouseCursorState.Arrow;
                _currentBg = _states.Hover;
            }
            else
            {
                CursorManager.State = MouseCursorState.Hand;
            }

            if (_isFocused && KeyboardManager.TryReadKey(out var info))
                HandleKey(info);

            UpdateTextOffset();
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            _bnds = new(x, y, Width, Height);

            var shouldShowPlaceholder = string.IsNullOrEmpty(Text) && !_isFocused;

            canvas.DrawFilledRoundedRectangle(_currentBg, x, y, Width, Height, Radii.TextBox);

            if (shouldShowPlaceholder)
            {
                var placeholderColor = ColorHelper.Darken(Foreground, 20);

                FontManager.DrawString(canvas, Font, Placeholder ?? "", Weight, placeholderColor, FontSize,
                    HorizontalAlignment.Left, VerticalAlignment.Center, _bnds);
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

                FontManager.DrawString(_textCanvas, Font, Text, Weight, Foreground, FontSize,
                    HorizontalAlignment.Left, VerticalAlignment.Center, textBounds);

                canvas.DrawCanvas(_textCanvas, x + Padding, y);

                if (_isFocused)
                {
                    var beforeCursor = Text[.._cursor];
                    var cursorX = FontManager.Measure(beforeCursor, Font, Weight, FontSize).Width;

                    canvas.DrawRectangle(
                        Foreground, x + Padding + cursorX - _textOffset,
                        y, 1,
                        Height
                    );
                }
            }
        }
    }
}
