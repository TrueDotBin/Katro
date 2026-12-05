using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Katro.Interface.Colors;

namespace Katro.Interface.Images
{
    /// <summary>
    /// Utilities for lightening or darkening an image.
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Creates a new bitmap based off the provided integer array.
        /// </summary>
        /// <remarks>
        /// This was created because one of <see cref="Bitmap"/>'s constructors requires a byte[] for raw pixel data.
        /// </remarks>
        public static Bitmap Create(int width, int height, int[] rawData, ColorDepth depth)
        {
            var pixels = new byte[rawData.Length * sizeof(int)];
            Buffer.BlockCopy(rawData, 0, pixels, 0, pixels.Length);

            return new(width, height, pixels, depth);
        }

        /// <summary>
        /// Copies the source image to a new one.
        /// </summary>
        public static Bitmap Copy(Image source)
        {
            var data = source.RawData;
            var pixels = new byte[data.Length * sizeof(int)];
            Buffer.BlockCopy(data, 0, pixels, 0, pixels.Length);

            return new(source.Width, source.Height, pixels, source.ColorDepth);
        }

        /// <summary>
        /// Makes an image lighter.
        /// </summary>
        public static Image Lighten(Image source, int intensity)
        {
            var pixels = source.RawData;

            for (int i = 0; i < pixels.Length; i++)
            {
                var pixel = pixels[i];

                var color = Color.FromArgb(pixel);
                var lightened = ColorHelper.Lighten(color, intensity);

                pixels[i] = lightened.ToArgb();
            }

            return Create(source.Width, source.Height, pixels, source.ColorDepth);
        }

        /// <summary>
        /// Makes an image darker.
        /// </summary>
        public static Image Darken(Image source, int intensity)
        {
            var pixels = source.RawData;

            for (int i = 0; i < pixels.Length; i++)
            {
                var pixel = pixels[i];

                var color = Color.FromArgb(pixel);
                var lightened = ColorHelper.Darken(color, intensity);

                pixels[i] = lightened.ToArgb();
            }

            return Create(source.Width, source.Height, pixels, source.ColorDepth);
        }
    }
}
