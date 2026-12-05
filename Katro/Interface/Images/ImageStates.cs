using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Controls;
using Katro.Interface.Images;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// The images for each interactable element's state.
    /// </summary>
    public sealed class ImageStates
    {
        /// <summary>
        /// The image to use when the control isn't being interacted with.
        /// </summary>
        public Image Normal { get; }

        /// <summary>
        /// The image to use when the mouse is over the control's bounds.
        /// </summary>
        public Image Hover { get; }

        /// <summary>
        /// The image to use when the control is pressed.
        /// </summary>
        public Image Press { get; }

        /// <summary>
        /// Creates all the images from the base image.
        /// </summary>
        public ImageStates(Image normal)
        {
            Normal = normal;
            Hover = ImageHelper.Lighten(Normal, 10);
            Press = ImageHelper.Darken(Normal, 10);
        }
    }
}
