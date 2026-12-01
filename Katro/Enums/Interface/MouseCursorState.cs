using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Enums.Interface
{
    /// <summary>
    /// Which image the mouse cursor should use.
    /// </summary>
    public enum MouseCursorState
    {
        /// <summary>
        /// The default cursor image.
        /// </summary>
        Arrow,

        /// <summary>
        /// The cursor is hovering over an interactive control.
        /// </summary>
        Hand,

        /// <summary>
        /// The cursor is hovering over editable text.
        /// </summary>
        Text
    }
}
