using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Interface.Controls;
using Katro.Interface.Fonts;
using Katro.Interface.Icons;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// The desktop environment for Katro.
    /// </summary>
    public class KTDesktop
    {
        /// <summary>
        /// The current display that every pixel is drawn on.
        /// </summary>
        public Canvas Display { get; }

        /// <summary>
        /// The current taskbar.
        /// </summary>
        public Taskbar Taskbar { get; }

        public KTDesktop(Canvas display)
        {
            Display = display;
            Taskbar = new();
        }

        /// <summary>
        /// Draws the interface on the display.
        /// </summary>
        public void Draw()
        {
            Display.DrawImage(WallpaperManager.Current, 0, 0, Display.Width, Display.Height);
            DesktopIconManager.Draw(Display, y: Taskbar.Height + Taskbar.Margin);

            WindowManager.Draw(Display);

            Taskbar.Draw(Display);

            CursorManager.Draw(Display);
            Display.Display();
        }

        /// <summary>
        /// Updates the window manager, taskbar, etc.
        /// </summary>
        public void Update()
        {
            MouseButtonManager.Update();
            KeyboardPressManager.Update();

            Taskbar.Update();
            DesktopIconManager.Update(y: Taskbar.Height + Taskbar.Margin);
            ProcessManager.Update();
            WindowManager.Update();
        }
    }
}
