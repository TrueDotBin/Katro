using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Enums.Interface
{
    /// <summary>
    /// How a window should be positioned.
    /// </summary>
    public enum WindowPositionMode
    {
        /// <summary>
        /// The window decides its own position.
        /// </summary>
        Manual,

        /// <summary>
        /// New windows get moved on top of the previous window.
        /// </summary>
        Cascade,

        /// <summary>
        /// The window is centered on the screen.
        /// </summary>
        Center
    }
}
