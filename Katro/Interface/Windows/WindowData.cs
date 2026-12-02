using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// Information about a window.
    /// </summary>
    public class WindowData(string title, int width, int height, WindowPosition position)
    {
        /// <summary>
        /// The title of this window.
        /// </summary>
        public string Title { get; set; } = title;

        /// <summary>
        /// The position of this window.
        /// </summary>
        public WindowPosition Position { get; set; } = position;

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
