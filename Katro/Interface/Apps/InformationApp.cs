using Katro.Interface.Processing;
using System;
using System.Collections.Generic;
using System.Text;
using Katro.Interface.Windows;
using Katro.Interface.Controls;
using Katro.Enums.Interface;
using Katro.Interface.Management;
using Katro.Users;
using Katro.Interface.Colors;

namespace Katro.Interface.Apps
{
    /// <summary>
    /// An app that displays information about the system.
    /// </summary>
    public sealed class InformationApp : Process
    {
        private const int Padding = 30;
        private const int VerticalPadding = 40;
    
        public InformationApp()
        {
            Window = new()
            {
                Data = new("Information",  0, 0, new(WindowPositionMode.Cascade, 10, 50))
            };

            var mainPanel = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                X = 10,
                Y = 10,
                Spacing = 10,
                Padding = 2
            };

            var desktop = DesktopManager.GetDesktop();
            var screenWidth = desktop?.Display.Width ?? 800;
            var screenHeight = desktop?.Display.Height ?? 600;
            var refreshRate = desktop?.Display.RefreshRate;
            var displayName = desktop?.Display.Name ?? "Display";

            string[] infos =
            [
                $"Version: {Info.Version}",
                $"Developer: {Info.Developer}",
                "",
                $"Username: {UserManager.CurrentUser.Username}",
                $"Home Directory: {UserManager.CurrentUser.HomeDirectory}",
                $"Users: {UserManager.GetUsers().Count} user(s)",
                "",
                $"Screen size: {screenWidth}x{screenHeight}",
                $"Display name: {displayName}",
                $"Refresh rate: {refreshRate} Hz",
                "",
                $"Current theme: {PaletteManager.Current.Name}",
                "",
                $"Built with Cosmos {Kernel.VersionString}" // cosmos property that displays the current cosmos version
            ];

            var headingLabel = new Label("About this system", FontManager.Inter, 32, Fonts.FontWeight.Bold);
            var infoControls = new List<UIControl>();

            foreach (var info in infos)
            {
                if (info.Length == 0)
                {
                    infoControls.Add(new Spacer());
                    continue;
                }

                var infoLabel = new Label(info, FontManager.Inter);
                infoControls.Add(infoLabel);
            }

            mainPanel.AddControl(headingLabel);
            mainPanel.AddControl(new Spacer(5));

            foreach (var infoControl in infoControls)
            {
                mainPanel.AddControl(infoControl);
            }

            Window.AddControl(mainPanel);

            Window.Data.Width = mainPanel.Width + Padding;
            Window.Data.Height = mainPanel.Height + VerticalPadding;

            AssociateWindow();
            WindowManager.RecalculatePosition(Window);
        }
    }
}
