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
            if (width <= 0 || height <= 0)
                return;

            var maxRadius = Math.Min(width, height) / 2;
            radius = Math.Clamp(radius, 0, maxRadius);

            if (radius == 0)
            {
                canvas.DrawBlendedRectangle(color, x, y, width, height);
                return;
            }

            var inset = radius;
            var radiusSquared = radius * radius;

            canvas.DrawLine(color,
                x + radius, y,
                x + width - radius - 1, y);

            canvas.DrawLine(color,
                x + radius, y + height - 1,
                x + width - radius - 1, y + height - 1);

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

                canvas.DrawLine(color, x + inset, y + i, x + inset, y + i);

                canvas.DrawLine(color, x + width - 1 - inset, y + i,
                    x + width - 1 - inset, y + i);

                canvas.DrawLine(color, x + inset, y + height - 1 - i,
                    x + inset, y + height - 1 - i);

                canvas.DrawLine(color, x + width - 1 - inset, y + height - 1 - i,
                    x + width - 1 - inset, y + height - 1 - i);
            }

            if (height - radius * 2 > 0)
            {
                canvas.DrawLine(color,
                    x, y + radius,
                    x, y + height - radius - 1);

                canvas.DrawLine(color,
                    x + width - 1, y + radius,
                    x + width - 1, y + height - radius - 1);
            }
        }

        /// <summary>
        /// Draws a filled rectangle with rounded corners.
        /// </summary>
        public static void DrawFilledRoundedRectangle(this Canvas canvas, Color color, int x, int y, int width, int height, int radius)
        {
            if (width <= 0 || height <= 0)
                return;

            var maxRadius = Math.Min(width, height) / 2;
            radius = Math.Clamp(radius, 0, maxRadius);

            if (radius == 0)
            {
                canvas.DrawBlendedFilledRectangle(color, x, y, width, height);
                return;
            }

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
                canvas.DrawBlendedFilledRectangle(color, x, y + radius, width, height - radius * 2);
        }
    }
}
