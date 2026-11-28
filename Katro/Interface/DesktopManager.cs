using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// Manages the current desktop environment.
    /// </summary>
    public static class DesktopManager
    {
        private static KTDesktop? _desktop;

        /// <summary>
        /// Initializes the desktop with a default resolution.
        /// </summary>
        public static void Initialize()
        {
            if (_desktop is not null)
                return;

            var canvas = Canvas.GetFullScreen();
            _desktop = new(canvas);
        }

        /// <summary>
        /// Initializes the desktop.
        /// </summary>
        public static void Initialize(int width, int height)
        {
            if (_desktop is not null)
                return;

            var canvas = Canvas.GetFullScreen(new Mode(width, height, ColorDepth.ColorDepth32));
            _desktop = new(canvas);
        }

        /// <summary>
        /// Displays the desktop.
        /// </summary>
        public static void Draw()
            => _desktop?.Draw();
        
        /// <summary>
        /// Stops the desktop.
        /// </summary>
        public static void Stop()
        {
            _desktop = null;
            Canvas.DisableFullScreen();
        }
    }
}
