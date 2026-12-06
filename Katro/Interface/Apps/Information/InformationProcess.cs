using Katro.Constants.Interface;
using Katro.Enums.Interface;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Dialogs;
using Katro.Interface.Localization;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using Katro.Users;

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
                Data = new(Translator.T(TranslationKeys.Info.AppTitle), 0, 0, new(WindowPositionMode.Cascade, 10, 50))
            };

            var mainPanel = new StackPanel()
            {
                Orientation = Orientation.Vertical,
                X = 10,
                Y = 10,
                Spacing = 10,
                Padding = 2
            };

            var headingLabel = new Label(Translator.T(TranslationKeys.Info.Heading), FontManager.Inter,
                FontSizes.Heading, Fonts.FontWeight.Bold);

            var infoControls = new List<UIControl>();

            var systemInfoPanel = Section
            (
                Translator.T(TranslationKeys.Info.SystemSection),
                InfoPanel(Translator.T(TranslationKeys.Info.VersionField), Info.Version),
                InfoPanel(Translator.T(TranslationKeys.Info.DeveloperField), Info.Developer),
                InfoPanel(Translator.T(TranslationKeys.Info.DevelopedWithField), $"Cosmos {Kernel.VersionString}")
            );

            var userInfoPanel = Section
            (
                Translator.T(TranslationKeys.Info.UserSection),
                InfoPanel(Translator.T(TranslationKeys.Info.UsernameField), UserManager.CurrentUser.Username),
                InfoPanel(Translator.T(TranslationKeys.Info.HomeDirField), UserManager.CurrentUser.HomeDirectory),
                InfoPanel(Translator.T(TranslationKeys.Info.UserCountField), UserManager.GetUsers().Count)
            );

            var desktop = DesktopManager.GetDesktop();

            if (desktop is null)
            {
                MessageDialog.Show(Translator.T(TranslationKeys.Dialogs.ErrorTitle),
                    Translator.T(TranslationKeys.Dialogs.FailedToGetDesktop), (_) =>
                {
                    ProcessManager.Terminate(this);
                }, "OK");

                return;
            }

            var screenWidth = desktop.Display.Width;
            var screenHeight = desktop.Display.Height;
            var refreshRate = desktop.Display.RefreshRate;
            var displayName = desktop.Display.Name;

            var displayInfoSection = Section
            (
                Translator.T(TranslationKeys.Info.DisplaySection),
                InfoPanel(Translator.T(TranslationKeys.Info.ResolutionField), $"{screenWidth} x {screenHeight}"),
                InfoPanel(Translator.T(TranslationKeys.Info.RefreshRateField), $"{refreshRate} Hz")
            );

            var appearanceInfoSection = Section
            (
                Translator.T(TranslationKeys.Info.AppearanceSection),
                InfoPanel(Translator.T(TranslationKeys.Info.ThemeField), PaletteManager.Current.Name)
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
