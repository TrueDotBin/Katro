using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// Information about a window.
    /// </summary>
    public class WindowData(string title, int x, int y, int width, int height)
    {
        /// <summary>
        /// The title of this window.
        /// </summary>
        public string Title { get; set; } = title;

        /// <summary>
        /// The X position of the window.
        /// </summary>
        public int X { get; set; } = x;

        /// <summary>
        /// The Y position of the window.
        /// </summary>
        public int Y { get; set; } = y;

        /// <summary>
        /// The width of the window.
        /// </summary>
        public int Width { get; set; } = width;

        /// <summary>
        /// The height of the window.
        /// </summary>
        public int Height { get; set; } = height;

        /// <summary>
        /// Whether this window shouldn't have a title bar.
        /// </summary>
        public bool Borderless { get; set; }
    }
}
