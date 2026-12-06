
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Management;
using Katro.Interface.Text;
using System.Drawing;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that allows the user to input multiline text.
    /// </summary>
    public sealed class LineBox : UIControl
    {
        /// <summary>
        /// The placeholder for this line box (also known as the hint)
        /// </summary>
        public string? Placeholder { get; set; }

        /// <summary>
        /// The text that the user has entered.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// The settings for this line box's label.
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
        private int _cursorX = 0;
        private int _cursorY = 0;
        private int _textOffsetX;
        private int _textOffsetY;
        private readonly Canvas _textCanvas;
        private ColorStates _states;

        public LineBox(FontFamily font, int width, int height, int size = FontSizes.Normal, FontWeight weight = FontWeight.Regular, string? placeholder = null)
        {
            LabelSettings = new(font, weight, size);
            Placeholder = placeholder;
            Width = width;
            Height = height;

            var clipWidth = Width - Padding * 2;
            var clipHeight = Height - Padding * 2;
            _textCanvas = new Canvas(clipWidth, clipHeight);

            _states = new(Background);
        }

        private void HandleKey(KeyEvent key)
        {
            switch (key.Key)
            {
                case Key.Backspace:
                    {
                        var index = GetCursorIndex();

                        if (index > 0)
                        {
                            Text = Text.Remove(index - 1, 1);

                            if (_cursorX > 0)
                                _cursorX--;
                            else if (_cursorY > 0)
                            {
                                _cursorY--;
                                _cursorX = Text.Split('\n')[_cursorY].Length;
                            }
                        }

                        break;
                    }

                case Key.LeftArrow:
                    {
                        if (_cursorX > 0)
                        {
                            _cursorX--;
                        }
                        else if (_cursorY > 0)
                        {
                            _cursorY--;

                            var line = Text.Split('\n')[_cursorY];
                            _cursorX = line.Length;
                        }

                        break;
                    }

                case Key.RightArrow:
                    {
                        var lines = Text.Split('\n');
                        var line = lines[_cursorY];

                        if (_cursorX < line.Length)
                        {
                            _cursorX++;
                        }
                        else if (_cursorY < lines.Length - 1)
                        {
                            _cursorY++;
                            _cursorX = 0;
                        }

                        break;
                    }

                case Key.DownArrow:
                    {
                        var lines = Text.Split('\n');

                        if (_cursorY < lines.Length - 1)
                        {
                            _cursorY++;

                            var line = lines[_cursorY];
                            if (_cursorX > line.Length)
                                _cursorX = line.Length;
                        }

                        break;
                    }

                case Key.UpArrow:
                    {
                        var lines = Text.Split('\n');

                        if (_cursorY > 0)
                        {
                            _cursorY--;

                            var line = lines[_cursorY];
                            if (_cursorX > line.Length)
                                _cursorX = line.Length;
                        }

                        break;
                    }

                case Key.Home:
                    _cursorX = 0;
                    break;

                case Key.End:
                    {
                        var line = Text.Split('\n')[_cursorY];
                        _cursorX = line.Length;
                        break;
                    }

                case Key.Enter:
                    {
                        var index = GetCursorIndex();
                        Text = Text.Insert(index, "\n");

                        _cursorY++;
                        _cursorX = 0;

                        break;
                    }

                default:
                    {
                        var c = key.KeyChar;

                        if (char.IsControl(c))
                            break;

                        var index = GetCursorIndex();
                        Text = Text.Insert(index, c.ToString());
                        _cursorX++;

                        break;
                    }
            }
        }

        private int GetCursorIndex()
        {
            var lines = Text.Split('\n');

            int index = 0;

            for (int i = 0; i < _cursorY; i++)
                index += lines[i].Length + 1;

            return index + _cursorX;
        }

        private void UpdateTextOffset()
        {
            var index = GetCursorIndex();
            var beforeCursor = Text[..index];
            var (cursorX, cursorY) = FontManager.Measure(beforeCursor, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize);
            var availableWidth = Width - Padding * 2;
            var availableHeight = Height - Padding * 2;

            if (cursorX - _textOffsetX > availableWidth)
                _textOffsetX = cursorX - availableWidth;

            if (cursorX < _textOffsetX)
                _textOffsetX = cursorX;

            if (cursorY - _textOffsetY > availableHeight)
                _textOffsetY = cursorY - availableHeight;

            if (cursorY < _textOffsetY)
                _textOffsetY = cursorY;

            _textOffsetX = Math.Clamp(_textOffsetX, 0, Math.Max(0, cursorX));
            _textOffsetY = Math.Clamp(_textOffsetY, 0, Math.Max(0, cursorY - availableHeight));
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
                    LabelSettings.FontSize, HorizontalAlignment.Left, VerticalAlignment.Top, Bounds);
            }
            else
            {
                _textCanvas.Clear(Color.Transparent);

                var textBounds = new Rectangle(
                    -_textOffsetX,
                    -_textOffsetY,
                    _textCanvas.Width,
                    _textCanvas.Height
                );

                FontManager.DrawString(_textCanvas, LabelSettings.Font, Text, LabelSettings.Weight,
                    LabelSettings.Color, LabelSettings.FontSize, HorizontalAlignment.Left, VerticalAlignment.Top, textBounds);

                canvas.DrawCanvas(_textCanvas, x + Padding, y + Padding);

                if (IsFocused)
                {
                    var index = GetCursorIndex();
                    var beforeCursor = Text[..index];

                    var (cursorX, cursorY) =
                        FontManager.MeasureCaret(beforeCursor, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize);

                    var height = FontManager.Measure("A", LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize).Height;

                    canvas.DrawRectangle(
                        LabelSettings.Color,
                        x + Padding + cursorX - _textOffsetX,
                        y + Padding + cursorY - _textOffsetY,
                        1,
                        height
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
