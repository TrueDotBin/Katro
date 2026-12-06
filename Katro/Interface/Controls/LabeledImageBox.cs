using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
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
    /// Displays an image with a label and optionally does something when clicked.
    /// </summary>
    public sealed class LabeledImageBox : ImageBox
    {
        /// <summary>
        /// The settings for this image's label.
        /// </summary>
        public LabelSettings LabelSettings { get; set; }

        /// <summary>
        /// The text to use as the icon label.
        /// </summary>
        public string Label { get; set; }

        private const int LabelMargin = 5;

        public LabeledImageBox(Image image, int width, int height, int offsetX = 0, int offsetY = 0, byte opacity = 255,
            string text = "", FontFamily? font = null, int size = FontSizes.Normal, FontWeight weight = FontWeight.Regular)
            : base(image, width, height, offsetX, offsetY, opacity)
        {
            if (font is null)
                throw new NullReferenceException("Please set a font!");

            Label = text;
            Height = Image.Height + size + LabelMargin;
            LabelSettings = new(font, weight, size);
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            base.Draw(canvas, x, y);

            var rect = new Rectangle(x, y, Width, Height);

            FontManager.DrawString(canvas, LabelSettings.Font, Label, LabelSettings.Weight, LabelSettings.Color, LabelSettings.FontSize,
                HorizontalAlignment.Center, VerticalAlignment.Bottom, rect);
        }
    }
}
