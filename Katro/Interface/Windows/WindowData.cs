using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// Information about a window.
    /// </summary>
    public class WindowData(string title, Rectangle rect)
    {
        /// <summary>
        /// The title of this window.
        /// </summary>
        public string Title { get; set; } = title;

        /// <summary>
        /// The full bounds of the window, including the title bar.
        /// </summary>
        public Rectangle Bounds { get; set; } = rect;

        /// <summary>
        /// Whether this window shouldn't have a title bar.
        /// </summary>
        public bool Borderless { get; set; }
    }
}
