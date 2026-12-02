using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that displays text.
    /// </summary>
    public sealed class Label : UIControl
    {
        /// <summary>
        /// The font to use for this label.
        /// </summary>
        public FontFamily Font { get; set; }

        /// <summary>
        /// The size of this label's font.
        /// </summary>
        public int FontSize { get; set; }

        /// <summary>
        /// The text to show.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// The weight to use for this label's font.
        /// </summary>
        public FontWeight Weight { get; set; }

        /// <summary>
        /// The color of this label.
        /// </summary>
        public Color Color { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);

        public Label(string text, FontFamily font, int size = 16, FontWeight weight = FontWeight.Regular)
        {
            Text = text;
            Font = font;
            FontSize = size;
            Weight = weight;

            var textSize = FontManager.Measure(Text, Font, Weight, FontSize);
            Width = textSize.Width;
            Height = textSize.Height;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            FontManager.DrawString(canvas, Font, Text, Weight, Color, FontSize, x, y);
        }
    }
}
