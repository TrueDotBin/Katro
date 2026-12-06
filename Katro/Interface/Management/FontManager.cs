using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Fonts;
using System.Drawing;
using TrueDotBin.CosmosUtils.Graphics;
using TrueDotBin.CosmosUtils.Resources;
using static System.Net.Mime.MediaTypeNames;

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
            var font = family.Fonts[weight];
            var lineOffset = 0;
            var lines = str.Split('\n');

            foreach (var line in lines)
            {
                var offsetRect = new Rectangle(rect.X + offsetX, rect.Y + offsetY + lineOffset, rect.Width, rect.Height);

                canvas.DrawStringAligned(line, font, size, color, offsetRect, horizontal, vertical);

                lineOffset += Measure(line, family, weight, size).Height;
            }            
        }

        /// <summary>
        /// Draws a string using the specified font family.
        /// </summary>
        public static void DrawString(Canvas canvas, FontFamily family, string str,
            FontWeight weight, Color color, int size, int x, int y)
        {
            var font = family.Fonts[weight];
            var lineOffset = 0;
            var lines = str.Split('\n');

            foreach (var line in lines)
            {
                canvas.DrawString(line, font, size, color, x, y + lineOffset);
                lineOffset += Measure(line, family, weight, size).Height;
            }
        }

        /// <summary>
        /// Calculates the width of a string using the specified font.
        /// </summary>
        public static (int Width, int Height) Measure(string text, FontFamily family, FontWeight weight, int size = 16)
        {
            var font = family.Fonts[weight];
            var lines = text.Split('\n');
            var width = lines.Max(line => font.MeasureString(line, size));
            var height = font.GetLineHeight(size) * lines.Length;

            return (width, height);
        }

        /// <summary>
        /// Calculates the position of the caret.
        /// </summary>
        public static (int X, int Y) MeasureCaret(
            string text, FontFamily family, FontWeight weight, int size = 16)
        {
            var font = family.Fonts[weight];
            var lines = text.Split('\n');

            var currentLine = lines[^1];
            var x = font.MeasureString(currentLine, size);
            var y = font.GetLineHeight(size) * (lines.Length - 1);

            return (x, y);
        }
    }
}
