using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Interface.Colors;
using Katro.Interface.Input;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// Displays an image and optionally does something when clicked.
    /// </summary>
    public sealed class Icon : UIControl
    {
        /// <summary>
        /// The image that should be displayed.
        /// </summary>
        public Image Image { get; set; }

        /// <summary>
        /// The opacity of this image.
        /// </summary>
        public byte Opacity { get; set; }

        /// <summary>
        /// The action that gets executed when this icon is clicked.
        /// </summary>
        public Action? OnClick { get; set; }

        /// <summary>
        /// The X offset of the image.
        /// </summary>
        public int OffsetX { get; set; }

        /// <summary>
        /// The Y offset of the image.
        /// </summary>
        public int OffsetY { get; set; }

        private Rectangle _bnds;
        private bool _wasPressed;

        public Icon(Image image, int width, int height, int offsetX = 0, int offsetY = 0, byte opacity = 255)
        {
            Image = image;
            Width = width;
            Height = height;
            OffsetX = offsetX;
            OffsetY = offsetY;
            Opacity = opacity;
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            _bnds = new(x + OffsetX, y + OffsetY, Width, Height);

            var isPressed = MouseManager.LeftButton;

            if (MouseCollisionManager.IsColliding(_bnds))
            {
                CursorManager.State = Enums.Interface.MouseCursorState.Hand;
                if (isPressed && !_wasPressed)
                    OnClick?.Invoke();
            }
            else
            {
                CursorManager.State = Enums.Interface.MouseCursorState.Arrow;
            }

            _wasPressed = isPressed;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            canvas.DrawImage(Image, x + OffsetX, y + OffsetY, Width, Height, Opacity);
        }
    }
}
