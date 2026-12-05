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
        /// The color used for highlights and interactive elements.
        /// </summary>
        public abstract Color Accent { get; }

        /// <summary>
        /// The color used for text.
        /// </summary>
        public abstract Color Text { get; }

        /// <summary>
        /// The color used for the background of certain elements.
        /// </summary>
        public abstract Color Background { get; }

        /// <summary>
        /// The color used for main UI elements.
        /// </summary>
        public abstract Color Primary { get; }

        /// <summary>
        /// The color used for supporting UI elements.
        /// </summary>
        public abstract Color Secondary { get; }
    }
}
