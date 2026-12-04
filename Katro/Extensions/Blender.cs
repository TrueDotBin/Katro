using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Extensions
{
    /// <summary>
    /// Renders certain shapes that Cosmos doesn't alpha blend by default.
    /// </summary>
    public static class Blender
    {
        /// <summary>
        /// Draws an alpha-blended rectangle.
        /// </summary>
        public static void DrawBlendedRectangle(this Canvas canvas, Color color, int x, int y, int width, int height)
        {
            canvas.DrawLine(color, x, y, x, y + height);
            canvas.DrawLine(color, x + width, y, x + width, y + height);

            canvas.DrawLine(color, x + 1, y, x - 1 + width, y);
            canvas.DrawLine(color, x + 1, y + height, x - 1 + width, y + height);
        }

        /// <summary>
        /// Draws an alpha-blended filled rectangle.
        /// </summary>
        public static void DrawBlendedFilledRectangle(this Canvas canvas, Color color, int x, int y, int width, int height)
        {
            for (int i = 0; i < height; i++)
            {
                canvas.DrawLine(color, x, y + i, x + width, y + i);
            }
        }
    }
}
