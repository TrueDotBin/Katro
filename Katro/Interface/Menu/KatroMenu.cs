using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Extensions;
using Katro.Interface.Apps;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Icons;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Power;
using Katro.Users;
using System;
using System.Collections.Generic;
using System.Text;
using Cosmos.Kernel.System.Input;
using Katro.Interface.Apps.Information;

namespace Katro.Interface.Menu
{
    /// <summary>
    /// The application menu.
    /// </summary>
    public class KatroMenu : ControlHolder
    {
        private const int Margin = 10;
        
        /// <summary>
        /// The width of this menu.
        /// </summary>
        public int Width { get; set; } = 400;

        /// <summary>
        /// The height of this menu.
        /// </summary>
        public int Height { get; set; } = 600;

        /// <summary>
        /// Whether the menu is open.
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// The list of applications registered within Katro.
        /// </summary>
        public List<App> Applications { get; set; } =
        [
            new InformationApp()
        ];

        /// <summary>
        /// Toggles whether the menu is open.
        /// </summary>
        public void Toggle()
            => IsOpen = !IsOpen;

        public KatroMenu()
        {
            var topStackPanel = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                X = 10,
                Y = 10,
                Spacing = 10
            };

            var mainLabel = new Label("Katro", FontManager.Inter, 32, Fonts.FontWeight.Bold);
            var versionLabel = new Label($"Version {Info.Version}", FontManager.Inter);

            topStackPanel.AddControl(mainLabel);
            topStackPanel.AddControl(versionLabel);

            AddControl(topStackPanel);

            var userStackPanel = new StackPanel()
            {
                X = 10,
                Orientation = Orientation.Vertical,
                Spacing = 4
            };

            var usernameLabel = new Label(UserManager.CurrentUser.Username, FontManager.Inter, 24, Fonts.FontWeight.Bold);
            var userDirectoryLabel = new Label(UserManager.CurrentUser.HomeDirectory, FontManager.Inter, 16);
            
            userStackPanel.AddControl(usernameLabel);
            userStackPanel.AddControl(userDirectoryLabel);

            userStackPanel.Y = Height - userStackPanel.Height - 10;

            AddControl(userStackPanel);

            var actionStackPanel = new StackPanel()
            {
                Spacing = 10
            };

            var shutdownButton = new ImageBox(IconManager.Shutdown, 24, 24);
            shutdownButton.Clicked += () => MenuActions.Shutdown(this);

            var rebootButton = new ImageBox(IconManager.Reboot, 24, 24);
            rebootButton.Clicked += () => MenuActions.Reboot(this);

            actionStackPanel.AddControl(shutdownButton);
            actionStackPanel.AddControl(rebootButton);

            actionStackPanel.Y = userStackPanel.Y;
            actionStackPanel.X = Width - actionStackPanel.Width - 10;

            AddControl(actionStackPanel);

            var centerGrid = new GridPanel()
            {
                Spacing = 10,
                Columns = 5,
                Padding = 2,
                CellWidth = 64,
                CellHeight = 64
            };

            foreach (var app in Applications)
            {
                var appIcon = new ImageBox(app.Icon, 64, 64);
                appIcon.Clicked += () =>
                {
                    IsOpen = false;
                    app.Launch();
                };
                
                centerGrid.AddControl(appIcon);
            }

            AddControl(centerGrid);

            centerGrid.X = (Width - centerGrid.Width) / 2;
            centerGrid.Y = (Height - centerGrid.Height) / 2;
        }

        /// <summary>
        /// Updates this menu.
        /// </summary>
        public void UpdateMenu(int x, int y)
        {
            if (KeyboardPressManager.Pressed(Key.Escape) && IsOpen)
                IsOpen = false;

            Update(x, y);
        }

        /// <summary>
        /// Draws this menu.
        /// </summary>
        public void DrawMenu(int x, int y, Canvas canvas)
        {
            if (!IsOpen)
                return;

            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBody),
                x, y + Margin, Width, Height, Radii.Menu);

            Draw(x, y + Margin, canvas);
        }
    }
}
