using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that shows allows the user to scroll.
    /// </summary>
    public sealed class ScrollViewer : UIControl
    {
        /// <summary>
        /// The control that is used for the content.
        /// </summary>
        public UIControl Content { get; set; }

        /// <summary>
        /// The current position of this scroll viewer.
        /// </summary>
        public int ScrollOffset { get; set; }

        /// <inheritdoc/>
        public override bool CanScroll { get; } = true;

        private Canvas _scrollCanvas;

        public ScrollViewer(int width, int height, UIControl content)
        {
            Width = width;
            Height = height;
            Content = content;

            _scrollCanvas = new(width, height);
        }

        /// <inheritdoc/>
        public override void OnMouseWheel(int delta)
            => ScrollOffset = Math.Clamp(ScrollOffset + delta * 5, 0, Content.Height);

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            _scrollCanvas.Clear(Color.Transparent);
            Content.Draw(_scrollCanvas, 0, -ScrollOffset);

            canvas.DrawCanvas(_scrollCanvas, x, y);
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            base.Update(x, y);
            Content.Update(x, y - ScrollOffset);
        }
    }
}
