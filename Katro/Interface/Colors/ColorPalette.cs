using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// A base class that contains colors for foreground, background, etc.
    /// </summary>
    public abstract class ColorPalette
    {
        /// <summary>
        /// The name of this palette.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// The keys of each color.
        /// </summary>
        public abstract Dictionary<string, Color> Colors { get; }

        /// <summary>
        /// Gets the color of a key defined in this palette.
        /// </summary>
        public Color GetColor(string key)
        {
            if (!Colors.TryGetValue(key, out var color))
                throw new Exception($"Cannot find palette key {key}");

            return color;
        }
    }
}
