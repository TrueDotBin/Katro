using Katro.Constants.Interface;
using Katro.Interface.Colors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Management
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
        /// The list of registered palettes.
        /// </summary>
        public static Dictionary<string, ColorPalette> AllPalettes { get; set; } = [];

        /// <summary>
        /// Initializes all color palettes.
        /// </summary>
        public static void Initialize()
        {
            AllPalettes[Palettes.KatroDark] = new Dark();
            AllPalettes[Palettes.KatroLight] = new Light();

            Current = AllPalettes[Palettes.KatroDark];
        }
    }
}
