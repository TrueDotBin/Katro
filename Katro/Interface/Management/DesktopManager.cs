using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Apps;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Icons;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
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
        /// Gets the current desktop.
        /// </summary>
        public static KTDesktop? GetDesktop()
            => _desktop;

        /// <summary>
        /// Initializes the desktop with a default resolution.
        /// </summary>
        public static void Initialize()
        {
            if (IsRunning)
                return;

            CursorManager.Load();
            IconManager.Load();
            WallpaperManager.Load();
            FontManager.Load();
            PaletteManager.Initialize();

            var canvas = Canvas.GetFullScreen();
            DesktopIconManager.Load(canvas.Width);

            _desktop = new(canvas);

            ProcessManager.Start(new WelcomeProcess());

            IsRunning = true;
        }

        /// <summary>
        /// Updates the desktop.
        /// </summary>
        public static void Update()
            => _desktop?.Update();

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
