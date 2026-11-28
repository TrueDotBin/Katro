using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Rendering3D;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages all open windows.
    /// </summary>
    public static class WindowManager
    {
        /// <summary>
        /// The list of all open windows.
        /// </summary>
        public static List<UIWindow> Windows { get; set; } = [];

        private static UIWindow? _currentFocus;
        private static int _lastX;
        private static int _lastY;
        private const int TitlebarHeight = 20;
        private const int TitlebarMargin = 5;

        private static void DrawWindowBody(Canvas canvas, WindowData data)
        {
            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBody), data.X, data.Y,
                data.Width, data.Height, Radii.Window);

            canvas.DrawRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBorder), data.X, data.Y,
                data.Width, data.Height, Radii.Window);
        }

        private static void DrawWindowTitlebar(Canvas canvas, WindowData data)
        {
            if (data.Borderless)
                return;

            var titleBarRect = new Rectangle(data.X + TitlebarMargin, data.Y + TitlebarMargin,
                data.Width - (TitlebarMargin * 2), TitlebarHeight);

            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowTitlebar), titleBarRect.X,
                titleBarRect.Y, titleBarRect.Width, titleBarRect.Height, Radii.Window);

            FontManager.DrawString
            (
                canvas, FontManager.Inter, data.Title, FontWeight.Bold,
                PaletteManager.Current.GetColor(ColorRoles.Foreground), 16, HorizontalAlignment.Center, VerticalAlignment.Center,
                titleBarRect
            );
        }

        private static void DrawWindow(Canvas canvas, UIWindow window)
        {
            DrawWindowBody(canvas, window.Data);
            DrawWindowTitlebar(canvas, window.Data);

            if (window.Data.Borderless)
                window.Draw(window.Data.X, window.Data.Y, canvas);
            else
                window.Draw(window.Data.X, window.Data.Y + TitlebarMargin + TitlebarHeight, canvas);
        }

        /// <summary>
        /// Allows the user to move each window.
        /// </summary>
        public static void Update()
        {
            if (_currentFocus is not null)
            {
                _currentFocus.Data.X = MouseManager.X - _lastX;
                _currentFocus.Data.Y = MouseManager.Y - _lastY;
            }

            foreach (var window in Windows.ToList())
            {
                var bounds = new Rectangle(window.Data.X + TitlebarMargin, window.Data.Y + TitlebarMargin,
                    window.Data.Width - TitlebarMargin, TitlebarHeight);

                if (MouseCollisionManager.IsColliding(bounds) && MouseManager.LeftButton)
                {
                    _currentFocus = window;
                    _lastX = MouseManager.X - _currentFocus.Data.X;
                    _lastY = MouseManager.Y - _currentFocus.Data.Y;
                }
                else
                {
                    _currentFocus = null;
                }

                if (window.Data.Borderless)
                    window.Update(window.Data.X, window.Data.Y);
                else
                    window.Update(window.Data.X, window.Data.Y + TitlebarMargin + TitlebarHeight);
            }
        }

        /// <summary>
        /// Draws every single window.
        /// </summary>
        public static void Draw(Canvas canvas)
        {
            foreach (var window in Windows.ToList())
            {
                DrawWindow(canvas, window);
            }
        }
    }
}
