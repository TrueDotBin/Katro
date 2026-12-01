using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Input
{
    /// <summary>
    /// Manages the state of the mouse's buttons.
    /// </summary>
    public static class MouseButtonManager
    {
        /// <summary>
        /// The left mouse button state.
        /// </summary>
        public static MouseButtonState LeftButton { get; private set; } = new();

        /// <summary>
        /// The right mouse button state.
        /// </summary>
        public static MouseButtonState RightButton { get; private set; } = new();

        /// <summary>
        /// The middle mouse button state.
        /// </summary>
        public static MouseButtonState MiddleButton { get; private set; } = new();

        /// <summary>
        /// Updates each mouse button state.
        /// </summary>
        public static void Update()
        {
            var wasLeftHeld = LeftButton.Held;
            var wasRightHeld = RightButton.Held;
            var wasMiddleHeld = MiddleButton.Held;

            LeftButton.Held = MouseManager.LeftButton;
            RightButton.Held = MouseManager.RightButton;
            MiddleButton.Held = MouseManager.MiddleButton;

            LeftButton.Pressed = MouseManager.LeftButton && !wasLeftHeld;
            RightButton.Pressed = MouseManager.RightButton && !wasRightHeld;
            MiddleButton.Pressed = MouseManager.MiddleButton && !wasMiddleHeld;

            LeftButton.Released = !MouseManager.LeftButton && wasLeftHeld;
            RightButton.Released = !MouseManager.RightButton && wasRightHeld;
            MiddleButton.Released = !MouseManager.MiddleButton && wasMiddleHeld;
        }
    }
}
