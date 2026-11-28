using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages the current desktop environment.
    /// </summary>
    public static class DesktopManager
    {
        private static KTDesktop? _desktop;

        /// <summary>
        /// Whether the desktop is running.
        /// </summary>
        public static bool IsRunning { get; private set; }

        /// <summary>
        /// Initializes the desktop with a default resolution.
        /// </summary>
        public static void Initialize()
        {
            if (IsRunning)
                return;

            var canvas = Canvas.GetFullScreen();
            _desktop = new(canvas);

            WallpaperManager.Load();
            FontManager.Load();
            PaletteManager.Initialize();

            IsRunning = true;
        }

        /// <summary>
        /// Initializes the desktop.
        /// </summary>
        public static void Initialize(int width, int height)
        {
            if (IsRunning)
                return;

            var canvas = Canvas.GetFullScreen(new Mode(width, height, ColorDepth.ColorDepth32));
            _desktop = new(canvas);

            WallpaperManager.Load();
            FontManager.Load();
            PaletteManager.Initialize();

            IsRunning = true;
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
            if (!IsRunning)
                return;

            _desktop = null;
            Canvas.DisableFullScreen();

            IsRunning = false;
        }
    }
}
