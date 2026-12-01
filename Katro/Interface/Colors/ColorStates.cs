using Katro.Interface.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// The colors for each interactable element's state.
    /// </summary>
    public sealed class ColorStates
    {
        /// <summary>
        /// The color to use when the control isn't being interacted with.
        /// </summary>
        public Color Normal { get; }

        /// <summary>
        /// The color to use when the mouse is over the control's bounds.
        /// </summary>
        public Color Hover { get; }

        /// <summary>
        /// The color to use when the control is pressed.
        /// <para>
        /// In the case of editable text controls, this will also be used when it is focused.
        /// </para>
        /// </summary>
        public Color Press { get; }

        /// <summary>
        /// Creates all the colors from the base color.
        /// </summary>
        public ColorStates(Color normal)
        {
            Normal = normal;
            Hover = ColorHelper.Lighten(Normal, 10);
            Press = ColorHelper.Darken(Normal, 10);
        }
    }
}
