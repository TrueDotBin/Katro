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
        /// The background color for most controls.
        /// </summary>
        public abstract Color Background { get; }

        /// <summary>
        /// The foreground color for most controls.
        /// </summary>
        public abstract Color Foreground { get; }

        /// <summary>
        /// The background color of a window's titlebar.
        /// </summary>
        public abstract Color WindowTitlebar { get; }

        /// <summary>
        /// The background color of a window's body.
        /// </summary>
        public abstract Color WindowBody { get; }

        /// <summary>
        /// The background color of a window's border.
        /// </summary>
        public abstract Color WindowBorder { get; }

        /// <summary>
        /// The background color of the taskbar.
        /// </summary>
        public abstract Color Taskbar { get; }
    }
}
