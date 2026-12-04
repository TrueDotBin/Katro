using Katro.Constants.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Text
{
    /// <summary>
    /// Settings for a control's label.
    /// </summary>
    public sealed class LabelSettings(FontFamily font, FontWeight weight, int size = 16)
    {
        /// <summary>
        /// The font to use for this label.
        /// </summary>
        public FontFamily Font { get; set; } = font;

        /// <summary>
        /// The size of this label's font.
        /// </summary>
        public int FontSize { get; set; } = size;

        /// <summary>
        /// The weight to use for this label's font.
        /// </summary>
        public FontWeight Weight { get; set; } = weight;

        /// <summary>
        /// The color of this label.
        /// </summary>
        public Color Color { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);
    }
}
