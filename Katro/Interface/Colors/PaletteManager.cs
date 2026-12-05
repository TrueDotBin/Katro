using Katro.Constants.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// Manages the current color palette.
    /// </summary>
    public static class PaletteManager
    {
        /// <summary>
        /// The current color palette.
        /// </summary>
        public static ColorPalette Current { get; set; }

        /// <summary>
        /// Katro's own dark palette.
        /// </summary>
        public static ColorPalette KatroDark { get; set; }

        /// <summary>
        /// Katro's own light palette.
        /// </summary>
        public static ColorPalette KatroLight { get; set; }

        /// <summary>
        /// Initializes all color palettes.
        /// </summary>
        public static void Initialize()
        {
            KatroDark = new Dark();
            KatroLight = new Light();

            Current = KatroDark;
        }
    }
}
