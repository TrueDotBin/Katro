using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Images;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// Utilities for lightening or darkening an image.
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Makes an image lighter.
        /// </summary>
        public static Image Lighten(Image source, int intensity)
        {
            var raw = new RawImage(source.Width, source.Height, source.RawData, source.ColorDepth);
            var pixels = raw.RawData;

            for (int i = 0; i < pixels.Length; i++)
            {
                var pixel = pixels[i];

                var color = Color.FromArgb(pixel);
                var lightened = ColorHelper.Lighten(color, intensity);

                pixels[i] = lightened.ToArgb();
            }

            return raw;
        }

        /// <summary>
        /// Makes an image darker.
        /// </summary>
        public static Image Darken(Image source, int intensity)
        {
            var raw = new RawImage(source.Width, source.Height, source.RawData, source.ColorDepth);
            var pixels = raw.RawData;

            for (int i = 0; i < pixels.Length; i++)
            {
                var pixel = pixels[i];

                var color = Color.FromArgb(pixel);
                var lightened = ColorHelper.Darken(color, intensity);

                pixels[i] = lightened.ToArgb();
            }

            return raw;
        }
    }
}
