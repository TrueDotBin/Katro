using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Management;
using Katro.Interface.Text;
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
        /// The settings for this label.
        /// </summary>
        public LabelSettings LabelSettings { get; set; }

        /// <summary>
        /// The text to show.
        /// </summary>
        public string Text { get; set; }

        public Label(string text, FontFamily font, int size = FontSizes.Normal, FontWeight weight = FontWeight.Regular)
        {
            Text = text;
            LabelSettings = new(font, weight, size);

            var textSize = FontManager.Measure(Text, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize);
            Width = textSize.Width;
            Height = textSize.Height;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            FontManager.DrawString(canvas, LabelSettings.Font, Text,
                LabelSettings.Weight, LabelSettings.Color, LabelSettings.FontSize, x, y);
        }
    }
}
