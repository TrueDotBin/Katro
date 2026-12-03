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
using TrueDotBin.CosmosUtils.Logging;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages the current desktop environment.
    /// </summary>
    public static class DesktopManager
    {
        private static Logger _logger = new("Desktop Manager");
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

            _logger.Log(LogLevel.Info, "Loading cursors");
            CursorManager.Load();

            _logger.Log(LogLevel.Info, "Loading icons");
            IconManager.Load();

            _logger.Log(LogLevel.Info, "Loading wallpapers");
            WallpaperManager.Load();

            _logger.Log(LogLevel.Info, "Loading fonts");
            FontManager.Load();

            _logger.Log(LogLevel.Info, "Loading color palettes");
            PaletteManager.Initialize();

            var canvas = Canvas.GetFullScreen();
            _logger.Log(LogLevel.Info, $"Screen size: {canvas.Width}x{canvas.Height}");

            _logger.Log(LogLevel.Info, "Loading desktop icons");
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
