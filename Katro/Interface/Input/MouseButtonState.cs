using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Input
{
    /// <summary>
    /// The states for a mouse button (currently held down, pressed, and released)
    /// </summary>
    public sealed class MouseButtonState
    {
        /// <summary>
        /// Whether this mouse button is currently being held.
        /// </summary>
        public bool Held { get; set; }

        /// <summary>
        /// Whether this mouse button was pressed.
        /// </summary>
        public bool Pressed { get; set; }

        /// <summary>
        /// Whether this mouse button was released.
        /// </summary>
        public bool Released { get; set; }
    }
}
