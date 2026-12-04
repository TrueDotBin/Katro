using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Extensions
{
    /// <summary>
    /// Draws a rectangle with rounded corners.
    /// </summary>
    public static class RoundedCorners
    {
        /// <summary>
        /// Draws a rectangle with rounded corners.
        /// </summary>
        public static void DrawRoundedRectangle(this Canvas canvas, Color color, int x, int y, int width, int height, int radius)
        {
            if (radius == 0)
            {
                canvas.DrawRectangle(color, x, y, width, height);
                return;
            }

            var maxRadius = Math.Min(width, height) / 2;
            radius = Math.Clamp(radius, 0, maxRadius);

            var topLeft = new Point(x + radius, y + radius);
            var topRight = new Point(x + width - radius, y + radius);
            var bottomLeft = new Point(x + radius, y + height - radius);
            var bottomRight = new Point(x + width - radius, y + height - radius);

            canvas.DrawLine(color, x + radius, y, x + width - radius, y);
            canvas.DrawLine(color, x + radius, y + height, x + width - radius, y + height);
            canvas.DrawLine(color, x, y + radius, x, y + height - radius);
            canvas.DrawLine(color, x + width, y + radius, x + width, y + height - radius);

            canvas.DrawArc(color, topLeft.X, topLeft.Y, radius, radius, 180, 270);
            canvas.DrawArc(color, topRight.X, topRight.Y, radius, radius, 270, 360);
            canvas.DrawArc(color, bottomRight.X, bottomRight.Y, radius, radius, 0, 90);
            canvas.DrawArc(color, bottomLeft.X, bottomLeft.Y, radius, radius, 90, 180);
        }

        /// <summary>
        /// Draws a filled rectangle with rounded corners.
        /// </summary>
        public static void DrawFilledRoundedRectangle(this Canvas canvas, Color color, int x, int y, int width, int height, int radius)
        {
            if (radius == 0)
            {
                canvas.DrawFilledRectangle(color, x, y, width, height);
                return;
            }

            var maxRadius = Math.Min(width, height) / 2;
            radius = Math.Clamp(radius, 0, maxRadius);

            var inset = radius;
            var radiusSquared = radius * radius;

            for (int i = 0; i < radius; i++)
            {
                var distanceFromCenter = 2 * radius - 2 * i - 1;

                while (inset > 0)
                {
                    var dx = 2 * (radius - inset) + 1;
                    var dxSquared = dx * dx;
                    var dcSquared = distanceFromCenter * distanceFromCenter;

                    if (dxSquared + dcSquared > 4 * radiusSquared)
                        break;

                    inset--;
                }

                canvas.DrawLine(color,
                    x + inset, y + i,
                    x + width - 1 - inset, y + i);

                canvas.DrawLine(color,
                    x + inset, y + height - 1 - i,
                    x + width - 1 - inset, y + height - 1 - i);
            }

            if (height - radius * 2 > 0)
                canvas.DrawFilledRectangle(color, x, y + radius, width, height - radius * 2);
        }
    }
}
