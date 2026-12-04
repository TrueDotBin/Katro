using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Interface.Text;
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
        /// The settings for this button's label.
        /// </summary>
        public LabelSettings LabelSettings { get; set; }

        /// <summary>
        /// The text to show.
        /// </summary>
        public string Text { get; set; }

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
        /// The horizontal alignment of this button's label.
        /// </summary>
        public HorizontalAlignment HorizontalAlignment { get; set; } = HorizontalAlignment.Center;

        /// <summary>
        /// The vertical alignment of this button's label.
        /// </summary>
        public VerticalAlignment VerticalAlignment { get; set; } = VerticalAlignment.Center;

        private Action _onClick;
        private Color _currentBg;
        private ColorStates _states;

        private const int Padding = 5;

        public Button(string text, FontFamily font, Action onClick, int size = 16, FontWeight weight = FontWeight.Regular)
        {
            Text = text;
            _onClick = onClick;

            LabelSettings = new(font, weight, size);

            var textSize = FontManager.Measure(Text, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize);
            Width = textSize.Width + Padding;
            Height = textSize.Height + Padding;

            _states = new(Background);
            _currentBg = Background;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            canvas.DrawFilledRoundedRectangle(_currentBg, x, y, Width, Height, Radii.Button);

            FontManager.DrawString(canvas, LabelSettings.Font, Text, LabelSettings.Weight,
                LabelSettings.Color, 16, HorizontalAlignment, VerticalAlignment, Bounds);
        }

        /// <inheritdoc/>
        public override void OnClick()
            => _onClick.Invoke();

        /// <inheritdoc/>
        public override void OnMouseEnter()
        {
            _currentBg = _states.Hover;
            CursorManager.State = Enums.Interface.MouseCursorState.Hand;
        }

        /// <inheritdoc/>
        public override void OnMouseDown()
            => _currentBg = _states.Press;

        /// <inheritdoc/>
        public override void OnMouseLeave()
        {
            _currentBg = _states.Normal;
            CursorManager.State = Enums.Interface.MouseCursorState.Arrow;
        }
    }
}
