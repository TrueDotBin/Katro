using Katro.Enums.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// The position of a window.
    /// </summary>
    public class WindowPosition(WindowPositionMode mode = WindowPositionMode.Center, int x = 0, int y = 0)
    {
        /// <summary>
        /// How the window should be positioned.
        /// </summary>
        public WindowPositionMode Mode { get; set; } = mode;

        /// <summary>
        /// The X position of the window.
        /// </summary>
        public int X { get; set; } = x;

        /// <summary>
        /// The X position of the window.
        /// </summary>
        public int Y { get; set; } = y;
    }
}
