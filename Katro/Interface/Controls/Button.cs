using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that can be clicked.
    /// </summary>
    public sealed class Button : UIControl
    {
        /// <summary>
        /// The font to use for this button.
        /// </summary>
        public FontFamily Font { get; set; }

        /// <summary>
        /// The size of this font.
        /// </summary>
        public int FontSize { get; set; }

        /// <summary>
        /// The text to show.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// The weight to use for this font.
        /// </summary>
        public FontWeight Weight { get; set; }

        /// <summary>
        /// The color of this button.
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
        /// The color of this button's label.
        /// </summary>
        public Color Foreground { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);
        
        /// <summary>
        /// The horizontal alignment of this button's label.
        /// </summary>
        public HorizontalAlignment HorizontalAlignment { get; set; } = HorizontalAlignment.Center;

        /// <summary>
        /// The vertical alignment of this button's label.
        /// </summary>
        public VerticalAlignment VerticalAlignment { get; set; } = VerticalAlignment.Center;

        private Rectangle _bnds;
        private Action _onClick;
        private Color _currentBg;
        private ColorStates _states;

        private const int Padding = 5;

        public Button(string text, FontFamily font, Action onClick, int size = 16, FontWeight weight = FontWeight.Regular)
        {
            Text = text;
            Font = font;
            _onClick = onClick;
            FontSize = size;
            Weight = weight;

            var textSize = FontManager.Measure(Text, Font, Weight, FontSize);
            Width = textSize.Width + Padding;
            Height = textSize.Height + Padding;

            _states = new(Background);
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            _bnds = new(x, y, Width, Height);
            _currentBg = _states.Normal;

            if (MouseCollisionManager.IsColliding(_bnds))
            {
                _currentBg = _states.Hover;
                CursorManager.State = Enums.Interface.MouseCursorState.Hand;

                if (MouseButtonManager.LeftButton.Held)
                    _currentBg = _states.Press;

                if (MouseButtonManager.LeftButton.Released)
                    _onClick.Invoke();
            }
            else
            {
                CursorManager.State = Enums.Interface.MouseCursorState.Arrow;
            }
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            _bnds = new(x, y, Width, Height);

            canvas.DrawFilledRoundedRectangle(_currentBg, x, y, Width, Height, Radii.Button);
            FontManager.DrawString(canvas, Font, Text, Weight, Foreground, 16, HorizontalAlignment, VerticalAlignment, _bnds);
        }
    }
}
