using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// The desktop environment for Katro.
    /// </summary>
    public class KTDesktop(Canvas display)
    {
        /// <summary>
        /// The current display that every pixel is drawn on.
        /// </summary>
        public Canvas Display { get; } = display;

        /// <summary>
        /// Draws the interface on the display.
        /// </summary>
        public void Draw()
        {
            Display.Clear();
            
            Display.DrawString("Hello, World!", PCScreenFont.DefaultFont, Color.White, 10, 10);

            Display.Display();
        }
    }
}
