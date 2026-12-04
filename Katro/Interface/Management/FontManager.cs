using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;
using TrueDotBin.CosmosUtils.Logging;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages Katro's available fonts.
    /// </summary>
    public static class FontManager
    {
        /// <summary>
        /// The Inter font family.
        /// </summary>
        public static FontFamily Inter { get; private set; }

        private static bool _hasLoaded;

        /// <summary>
        /// Loads all the resources.
        /// </summary>
        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Fonts.TrueType.InterRegular.ttf",
                typeof(Kernel).Assembly, out var interRegBytes))
                return;


            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Fonts.TrueType.InterBold.ttf",
                typeof(Kernel).Assembly, out var interBoldBytes))
                return;

            Inter = new("Inter", new()
            {
                { FontWeight.Regular, new(interRegBytes) },
                { FontWeight.Bold, new(interBoldBytes) },
            });

            _hasLoaded = true;
        }

        /// <summary>
        /// Draws a string and aligns it using the specified font family.
        /// </summary>
        public static void DrawString(Canvas canvas, FontFamily family, string str,
            FontWeight weight, Color color, int size, HorizontalAlignment horizontal,
            VerticalAlignment vertical, Rectangle rect, int offsetX = 0, int offsetY = 0)
        {
            var offsetRect = new Rectangle(rect.X + offsetX, rect.Y + offsetY, rect.Width, rect.Height);

            var font = family.Fonts[weight];
            canvas.DrawStringAligned(str, font, size, color, offsetRect, horizontal, vertical);
        }

        /// <summary>
        /// Draws a string using the specified font family.
        /// </summary>
        public static void DrawString(Canvas canvas, FontFamily family, string str,
            FontWeight weight, Color color, int size, int x, int y)
        {
            var font = family.Fonts[weight];
            canvas.DrawString(str, font, size, color, x, y);
        }

        /// <summary>
        /// Calculates the width of a string using the specified font.
        /// </summary>
        public static (int Width, int Height) Measure(string text, FontFamily family, FontWeight weight, int size = 16)
        {
            var font = family.Fonts[weight];
            return (font.MeasureString(text, size), font.GetLineHeight(size));
        }
    }
}
