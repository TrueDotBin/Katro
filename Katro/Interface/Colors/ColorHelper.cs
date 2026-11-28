using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// Utilities for lightening or darkening a color.
    /// </summary>
    public static class ColorHelper
    {
        /// <summary>
        /// Makes a color lighter.
        /// </summary>
        public static Color Lighten(Color source, int intensity)
        {
            var r = Math.Clamp(source.R + intensity, 0, 255);
            var g = Math.Clamp(source.G + intensity, 0, 255);
            var b = Math.Clamp(source.B + intensity, 0, 255);

            return Color.FromArgb(source.A, r, g, b);
        }

        /// <summary>
        /// Makes a color darker.
        /// </summary>
        public static Color Darken(Color source, int intensity)
        {
            var r = Math.Clamp(source.R - intensity, 0, 255);
            var g = Math.Clamp(source.G - intensity, 0, 255);
            var b = Math.Clamp(source.B - intensity, 0, 255);

            return Color.FromArgb(source.A, r, g, b);
        }
    }
}
