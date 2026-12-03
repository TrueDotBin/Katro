using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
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
    /// Displays an image with a label and optionally does something when clicked.
    /// </summary>
    public sealed class LabeledImageBox : ImageBox
    {
        /// <summary>
        /// The font to use for the label.
        /// </summary>
        public FontFamily Font { get; set; } = FontManager.Inter;

        /// <summary>
        /// The size of the label's font.
        /// </summary>
        public int FontSize { get; set; } = 16;

        /// <summary>
        /// The text to use as the icon label.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// The weight to use for the label's font.
        /// </summary>
        public FontWeight Weight { get; set; } = FontWeight.Regular;

        /// <summary>
        /// The color of this icon's label.
        /// </summary>
        public Color Color { get; set; } = PaletteManager.Current.GetColor(ColorRoles.Foreground);

        private const int LabelMargin = 5;

        public LabeledImageBox(Image image, int width, int height, int offsetX = 0, int offsetY = 0, byte opacity = 255,
            string text = "", FontFamily? font = null, int size = 16, FontWeight weight = FontWeight.Regular)
            : base(image, width, height, offsetX, offsetY, opacity)
        {
            if (font is null)
                throw new NullReferenceException("Please set a font!");

            Label = text;
            Height = Image.Height + FontSize + LabelMargin;
            Font = font;
            Weight = weight;
            FontSize = size;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            base.Draw(canvas, x, y);

            var rect = new Rectangle(x, y, Width, Height);

            FontManager.DrawString(canvas, Font, Label, Weight, Color, FontSize,
                HorizontalAlignment.Center, VerticalAlignment.Bottom, rect);
        }
    }
}
