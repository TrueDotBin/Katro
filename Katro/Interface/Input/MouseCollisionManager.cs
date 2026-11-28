using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Input
{
    /// <summary>
    /// Detects whether the mouse is colliding with something else.
    /// </summary>
    public static class MouseCollisionManager
    {
        private static Rectangle _bnds => new(MouseManager.X, MouseManager.Y, 1, 1);

        /// <summary>
        /// Whether the mouse position intersects with the provided rectangle.
        /// </summary>
        public static bool IsColliding(Rectangle rect)
            => _bnds.IntersectsWith(rect);
    }
}
