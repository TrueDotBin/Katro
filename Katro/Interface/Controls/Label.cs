using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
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
    public sealed class Label(string text, FontFamily font, int size = 16, FontWeight weight = FontWeight.Regular) : UIControl
    {
        /// <summary>
        /// The font to use for this label.
        /// </summary>
        public FontFamily Font { get; set; } = font;

        /// <summary>
        /// The size of this font.
        /// </summary>
        public int FontSize { get; set; } = size;

        /// <summary>
        /// The text to show.
        /// </summary>
        public string Text { get; set; } = text;

        /// <summary>
        /// The weight to use for this font.
        /// </summary>
        public FontWeight Weight { get; set; } = weight;

        /// <summary>
        /// The color of this label.
        /// </summary>
        public Color Color { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);

        /// <inheritdoc/>
        public override void Draw(Canvas canvas)
        {
            FontManager.DrawString(canvas, Font, Text, Weight, Color, FontSize, X, Y);
        }
    }
}
