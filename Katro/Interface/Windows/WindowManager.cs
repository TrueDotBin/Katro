using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Rendering3D;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Fonts;
using Katro.Interface.Icons;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// Manages all open windows.
    /// </summary>
    public static class WindowManager
    {
        private static List<UIWindow> _windows = [];

        private static UIWindow? _currentFocus;
        private static int _lastX;
        private static int _lastY;
        private static bool _isGrabbing;
        private static bool _wasPressed;
        private static int _cascadeX;
        private static int _cascadeY;

        private const int ShadowOffset = 6;
        private const int CascadeOffset = 5;
        private const int TitlebarHeight = 24;
        private const int TitlebarMargin = 5;
        private const int ButtonMargin = 5;

        private static void DrawWindowBody(Canvas canvas, WindowData data)
        {
            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBody), data.Position.X, data.Position.Y,
                data.Width, data.Height, Radii.Window);

            canvas.DrawRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBorder), data.Position.X, data.Position.Y,
                data.Width, data.Height, Radii.Window);
        }

        private static void DrawWindowTitlebar(Canvas canvas, WindowData data)
        {
            if (data.Borderless)
                return;

            var titleBarRect = new Rectangle(data.Position.X + TitlebarMargin, data.Position.Y + TitlebarMargin,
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
            canvas.DrawShadow(window.Data.Position.X, window.Data.Position.Y, window.Data.Width, window.Data.Height,
                ShadowOffset, ShadowOffset);

            DrawWindowBody(canvas, window.Data);
            DrawWindowTitlebar(canvas, window.Data);

            if (window.Data.Borderless)
                window.Draw(window.Data.Position.X, window.Data.Position.Y, canvas);
            else
                window.Draw(window.Data.Position.X, window.Data.Position.Y + TitlebarMargin + TitlebarHeight, canvas);
        }

        private static void AddTitlebarControls(UIWindow window)
        {
            var size = TitlebarHeight - 2;
            var closeButton = new ImageBox(IconManager.Close, size, size)
            {
                X = window.Data.Width - size - TitlebarMargin - ButtonMargin,
                Y = -TitlebarHeight + (TitlebarHeight - size) / 2
            };

            closeButton.Clicked += () => Close(window);

            window.AddControl(closeButton);
        }

        private static (int X, int Y) DetermineWindowPosition(UIWindow window, int screenWidth = 0, int screenHeight = 0)
        {
            var position = window.Data.Position;

            switch (position.Mode)
            {
                case Enums.Interface.WindowPositionMode.Manual:
                    return (position.X, position.Y);

                case Enums.Interface.WindowPositionMode.Center:
                    if (screenWidth == 0 || screenHeight == 0)
                        return (0, 0);

                    var centerX = (screenWidth - window.Data.Width) / 2;
                    var centerY = (screenHeight - window.Data.Height) / 2;

                    return (centerX, centerY);

                case Enums.Interface.WindowPositionMode.Cascade:
                    var positionX = position.X + _cascadeX;
                    var positionY = position.Y + _cascadeY;

                    _cascadeX += CascadeOffset;
                    _cascadeY += CascadeOffset;

                    return (positionX, positionY);

                default:
                    return (0, 0);
            }
        }

        /// <summary>
        /// Updates every single window.
        /// </summary>
        public static void Update()
        {
            if (_currentFocus is not null && _isGrabbing && MouseManager.LeftButton)
            {
                _currentFocus.Data.Position.X = MouseManager.X - _lastX;
                _currentFocus.Data.Position.Y = MouseManager.Y - _lastY;
            }

            if (!MouseManager.LeftButton)
                _isGrabbing = false;

            var snapshot = _windows.ToList();
            for (int i = snapshot.Count - 1; i >= 0; i--)
            {
                var clicked = MouseManager.LeftButton && !_wasPressed;
                var window = snapshot[i];

                var bounds = new Rectangle(window.Data.Position.X + TitlebarMargin, window.Data.Position.Y + TitlebarMargin,
                    window.Data.Width - (TitlebarMargin * 2), TitlebarHeight);

                if (window.Data.Borderless)
                    window.Update(window.Data.Position.X, window.Data.Position.Y);
                else
                    window.Update(window.Data.Position.X, window.Data.Position.Y + TitlebarMargin + TitlebarHeight);

                if (!_windows.Contains(window))
                    continue;

                if (MouseCollisionManager.IsColliding(bounds) && clicked)
                {
                    _isGrabbing = true;
                    _currentFocus = window;
                    BringToFront(_currentFocus);

                    _lastX = MouseManager.X - _currentFocus.Data.Position.X;
                    _lastY = MouseManager.Y - _currentFocus.Data.Position.Y;

                    break;
                }
            }

            _wasPressed = MouseManager.LeftButton;
        }

        /// <summary>
        /// Draws every single window.
        /// </summary>
        public static void Draw(Canvas canvas)
        {
            foreach (var window in _windows.ToList())
            {
                DrawWindow(canvas, window);
            }
        }

        /// <summary>
        /// Brings a window to the front.
        /// </summary>
        public static void BringToFront(UIWindow window)
        {
            _windows.Remove(window);
            _windows.Add(window);
        }

        /// <summary>
        /// Gets the list of windows.
        /// </summary>
        public static IReadOnlyList<UIWindow> GetWindows()
            => _windows.ToList().AsReadOnly();

        /// <summary>
        /// Closes a window.
        /// </summary>
        public static void Close(UIWindow window)
        {
            if (window.Process is not null)
                ProcessManager.Stop(window.Process);

            _windows.Remove(window);
        }

        /// <summary>
        /// Adds a new window.
        /// </summary>
        public static void Open(UIWindow window)
        {
            var display = DesktopManager.GetDesktop()?.Display;
            var screenWidth = display?.Width ?? 0;
            var screenHeight = display?.Height ?? 0;

            var (x, y) = DetermineWindowPosition(window, screenWidth, screenHeight);
            window.Data.Position.X = x;
            window.Data.Position.Y = y;

            AddTitlebarControls(window);

            _windows.Add(window);
        }

        /// <summary>
        /// Recalculates the position for a window.
        /// </summary>
        public static void RecalculatePosition(UIWindow window)
        {
            var display = DesktopManager.GetDesktop()?.Display;
            var screenWidth = display?.Width ?? 0;
            var screenHeight = display?.Height ?? 0;

            var (x, y) = DetermineWindowPosition(window, screenWidth, screenHeight);
            window.Data.Position.X = x;
            window.Data.Position.Y = y;
        }
    }
}
