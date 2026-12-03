using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Extensions
{
    /// <summary>
    /// A utility for drawing a shadow.
    /// </summary>
    public static class Shadows
    {
        /// <summary>
        /// Draws a shadow.
        /// </summary>
        public static void DrawShadow(this Canvas canvas, int x, int y, int width, int height,
            int xOffset = 0, int yOffset = 0)
        {
            var shadowX = x + xOffset;
            var shadowY = y + yOffset;
            canvas.DrawNineSliced(DecorationManager.Shadow, shadowX, shadowY, width, height, 12);
        }
    }
}
