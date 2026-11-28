using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Interface.Controls;
using Katro.Interface.Fonts;
using Katro.Interface.Management;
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
            Display.DrawImage(WallpaperManager.Current, 0, 0, Display.Width, Display.Height);

            FontManager.DrawString(Display, FontManager.Inter, $"Katro {Info.Version}",
                FontWeight.Regular, PaletteManager.Current.GetColor(ColorRoles.Foreground), 16, 5, 5);

            WindowManager.Draw(Display);

            Display.DrawFilledRectangle(Color.White, MouseManager.X, MouseManager.Y, 5, 5);

            Display.Display();
        }

        /// <summary>
        /// Updates the window manager, taskbar, etc.
        /// </summary>
        public void Update()
        {
            ProcessManager.Update();
            WindowManager.Update();
        }
    }
}
