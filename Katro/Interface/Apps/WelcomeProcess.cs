using Katro.Enums.Interface;
using Katro.Interface.Controls;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using Katro.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Apps
{
    /// <summary>
    /// A process that welcomes the user.
    /// </summary>
    public sealed class WelcomeProcess : Process
    {
        public WelcomeProcess()
        {
            const int WindowWidth = 250;
            const int WindowHeight = 150;

            var desktop = DesktopManager.GetDesktop();
            var screenWidth = desktop?.Display.Width ?? 800;
            var screenHeight = desktop?.Display.Height ?? 600;

            var centerX = (screenWidth - WindowWidth) / 2;
            var centerY = (screenHeight - WindowHeight) / 2;

            Window = new()
            {
                Data = new("Welcome to Katro!", WindowWidth, WindowHeight, new(WindowPositionMode.Center))
            };

            var welcomeLabel = new Label("Welcome!", FontManager.Inter, 32, Fonts.FontWeight.Bold);
            var content = new Label($"You are currently logged in as {UserManager.CurrentUser.Username}.", FontManager.Inter);
            var closeButton = new Button("Close", FontManager.Inter, () => ProcessManager.Terminate(this));

            var stack = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                Spacing = 10,
                Padding = 10
            };

            stack.AddControl(welcomeLabel);
            stack.AddControl(content);
            stack.AddControl(closeButton);

            Window.AddControl(stack);

            AssociateWindow();
            WindowManager.RecalculatePosition(Window);
        }
    }
}
