using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Dialogs;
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

        private StackPanel InfoPanel(string infoLabel, object? value)
        {
            var infoPanel = new StackPanel()
            {
                Spacing = 10
            };

            var label = new Label(infoLabel, FontManager.Inter, weight: Fonts.FontWeight.Bold);
            var valueLabel = new Label(value?.ToString() ?? "None", FontManager.Inter);

            infoPanel.AddControl(label);
            infoPanel.AddControl(valueLabel);

            return infoPanel;
        }

        private StackPanel Section(string section, params UIControl[] controls)
        {
            var sectionPanel = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                Spacing = 10
            };

            var sectionTitleLabel = new Label(section, FontManager.Inter, FontSizes.Large, Fonts.FontWeight.Bold);
            sectionPanel.AddControl(sectionTitleLabel);

            foreach (var control in controls)
                sectionPanel.AddControl(control);

            return sectionPanel;
        }

        public InformationProcess()
        {
            Window = new()
            {
                Data = new("System Informatioon", 0, 0, new(WindowPositionMode.Cascade, 10, 50))
            };

            var mainPanel = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                X = 10,
                Y = 10,
                Spacing = 10,
                Padding = 2
            };

            var headingLabel = new Label("About Katro", FontManager.Inter, FontSizes.Heading, Fonts.FontWeight.Bold);
            var infoControls = new List<UIControl>();

            var systemInfoPanel = Section
            (
                "System",
                InfoPanel("Version", Info.Version),
                InfoPanel("Developer", Info.Developer),
                InfoPanel("Developed using", $"Cosmos {Kernel.VersionString}")
            );

            var userInfoPanel = Section
            (
                "User",
                InfoPanel("Username", UserManager.CurrentUser.Username),
                InfoPanel("Home Directory", UserManager.CurrentUser.HomeDirectory),
                InfoPanel("Users", UserManager.GetUsers().Count)
            );

            var desktop = DesktopManager.GetDesktop();

            if (desktop is null)
            {
                MessageDialog.Show("Error", "Failed to get current desktop", (_) =>
                {
                    ProcessManager.Terminate(this);
                }, ["OK"]);

                return;
            }

            var screenWidth = desktop.Display.Width;
            var screenHeight = desktop.Display.Height;
            var refreshRate = desktop.Display.RefreshRate;
            var displayName = desktop.Display.Name;

            var displayInfoSection = Section
            (
                "Display",
                InfoPanel("Resolution", $"{screenWidth} x {screenHeight}"),
                InfoPanel("Refresh Rate", $"{refreshRate} Hz")
            );

            var appearanceInfoSection = Section
            (
                "Appearance",
                InfoPanel("Theme", PaletteManager.Current.Name)
            );

            infoControls.Add(systemInfoPanel);
            infoControls.Add(userInfoPanel);
            infoControls.Add(displayInfoSection);
            infoControls.Add(appearanceInfoSection);

            mainPanel.AddControl(headingLabel);
            mainPanel.AddControl(new Spacer(5));

            foreach (var infoControl in infoControls)
            {
                mainPanel.AddControl(infoControl);
                mainPanel.AddControl(new Spacer(2)); // just so it has a bit of breathing room
            }

            Window.AddControl(mainPanel);

            Window.Data.Width = mainPanel.Width + Padding;
            Window.Data.Height = mainPanel.Height + VerticalPadding;

            AssociateWindow();
            WindowManager.RecalculatePosition(Window);
        }
    }
}
