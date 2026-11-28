using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Controls;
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

        private static void CreateTestWindow()
        {
            var window = new UIWindow()
            {
                Data = new("Test Window", 10, 10, 200, 100)
            };

            var welcomeLabel = new Label("Welcome!", FontManager.Inter, 32, Fonts.FontWeight.Bold)
            {
                X = 10,
                Y = 10
            };

            var content = new Label("This is a test window.", FontManager.Inter)
            {
                X = 10,
                Y = 47
            };

            window.AddControl(welcomeLabel);
            window.AddControl(content);

            WindowManager.Windows.Add(window);
        }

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

            CreateTestWindow();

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
