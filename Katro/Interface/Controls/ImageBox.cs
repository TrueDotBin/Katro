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
    public class ImageBox : UIControl
    {
        /// <summary>
        /// The image that should be displayed.
        /// </summary>
        public Image Image
        {
            get;
            set
            {
                field = value;

                _imageHeight = value.Height;
                _states = new(field);
            }
        }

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

        private int _imageHeight;
        private Rectangle _bnds;
        private Image _currentImage;
        private ImageStates _states;
        private bool _canInteract => OnClick is not null;

        public ImageBox(Image image, int width, int height, int offsetX = 0, int offsetY = 0, byte opacity = 255)
        {
            Image = image;
            Width = width;
            Height = height;
            OffsetX = offsetX;
            OffsetY = offsetY;
            Opacity = opacity;

            _imageHeight = height;
            _states = new(Image);
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            _bnds = new(x + OffsetX, y + OffsetY, Width, _imageHeight);
            _currentImage = Image;

            if (MouseCollisionManager.IsColliding(_bnds))
            {
                if (_canInteract)
                    _currentImage = _states.Hover;

                CursorManager.State = Enums.Interface.MouseCursorState.Hand;

                if (MouseButtonManager.LeftButton.Held && _canInteract)
                    _currentImage = _states.Press;

                if (MouseButtonManager.LeftButton.Released)
                    OnClick?.Invoke();
            }
            else
            {
                CursorManager.State = Enums.Interface.MouseCursorState.Arrow;
            }
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            canvas.DrawImage(_currentImage, x + OffsetX, y + OffsetY, Width, _imageHeight, Opacity);
        }
    }
}
