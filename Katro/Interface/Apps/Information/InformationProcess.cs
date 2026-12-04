using Katro.Enums.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Icons;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using Katro.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Apps.Information
{
    /// <summary>
    /// The process for <see cref="InformationApp"/>
    /// </summary>
    public sealed class InformationProcess : Process
    {
        private const int Padding = 30;
        private const int VerticalPadding = 45;

        private StackPanel InfoPanel(string label, object value)
        {
            var panel = new StackPanel()
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10
            };

            var mainLabel = new Label(label, FontManager.Inter, weight: Fonts.FontWeight.Bold);
            var valueLabel = new Label(value.ToString() ?? "None", FontManager.Inter);

            panel.AddControl(mainLabel);
            panel.AddControl(valueLabel);

            return panel;
        }

        private UIControl CreateInfoControl(string text)
        {
            if (text.Length == 0)
            {
                return new Spacer();
            }

            var separator = text.IndexOf(':');
            if (separator >= 0)
            {
                var label = text[..separator].Trim();
                var value = text[(separator + 1)..].Trim();
                return InfoPanel(label, value);
            }

            return new Label(text, FontManager.Inter);
        }

        public InformationProcess()
        {
            Window = new()
            {
                Data = new("About", 0, 0, new(WindowPositionMode.Cascade, 10, 50))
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
            var screenWidth = desktop?.Display.Width ?? 0;
            var screenHeight = desktop?.Display.Height ?? 0;
            var refreshRate = desktop?.Display.RefreshRate;
            var displayName = desktop?.Display.Name ?? "Display";

            string[] infos =
            [
                $"Version: {Info.Version}",
                $"Developer: {Info.Developer}",
                "",
                $"Username: {UserManager.CurrentUser.Username}",
                $"Home directory: {UserManager.CurrentUser.HomeDirectory}",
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

            var headingLabel = new Label("About", FontManager.Inter, 32, Fonts.FontWeight.Bold);
            var infoControls = new List<UIControl>();

            foreach (var info in infos)
            {
                var infoControl = CreateInfoControl(info);
                infoControls.Add(infoControl);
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
