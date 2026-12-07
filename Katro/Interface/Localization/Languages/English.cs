using Katro.Constants.Interface;

namespace Katro.Interface.Localization.Languages
{
    /// <summary>
    /// The English language.
    /// </summary>
    public sealed class English : Language
    {
        /// <inheritdoc/>
        public override string Name { get; } = "English";

        /// <inheritdoc/>
        public override Dictionary<string, string> Translations { get; } = new()
        {
            { TranslationKeys.LanguageNames.English, "English" },
            { TranslationKeys.LanguageNames.Polish, "Polish" },

            { TranslationKeys.Info.AppName, "About..." },
            { TranslationKeys.Info.AppTitle, "System Information" },
            { TranslationKeys.Info.Heading, "About Katro" },

            { TranslationKeys.Info.SystemSection, "System" },
            { TranslationKeys.Info.UserSection, "User" },
            { TranslationKeys.Info.DisplaySection, "Display" },
            { TranslationKeys.Info.AppearanceSection, "Appearance" },

            { TranslationKeys.Info.VersionField, "Version" },
            { TranslationKeys.Info.DeveloperField, "Developer" },
            { TranslationKeys.Info.DevelopedWithField, "Developed with" },

            { TranslationKeys.Info.UsernameField, "Username" },
            { TranslationKeys.Info.HomeDirField, "Home Directory" },
            { TranslationKeys.Info.UserCountField, "Users" },

            { TranslationKeys.Info.ResolutionField, "Resolution" },
            { TranslationKeys.Info.RefreshRateField, "Refresh Rate" },

            { TranslationKeys.Info.ThemeField, "Theme" },

            { TranslationKeys.Dialogs.ErrorTitle, "Error" },
            { TranslationKeys.Dialogs.WarningTitle, "Warning" },
            { TranslationKeys.Dialogs.InfoTitle, "Information" },
            { TranslationKeys.Dialogs.QuestionTitle, "Question" },

            { TranslationKeys.Dialogs.FailedToGetDesktop, "Failed to retrieve the desktop!" },
            { TranslationKeys.Dialogs.Reboot, "Are you sure you want to restart Katro?" },
            { TranslationKeys.Dialogs.Shutdown, "Are you sure you want to shut down Katro?" },

            { TranslationKeys.Dialogs.OkButton, "OK" },
            { TranslationKeys.Dialogs.CancelButton, "Cancel" },
            { TranslationKeys.Dialogs.YesButton, "Yes" },
            { TranslationKeys.Dialogs.NoButton, "No" },
            { TranslationKeys.Dialogs.BackToCliModeButton, "Back to CLI mode" },

            { TranslationKeys.DiagnosticsOverlay.RenderingSection, "Rendering" },
            { TranslationKeys.DiagnosticsOverlay.MemorySection, "Memory" },
            { TranslationKeys.DiagnosticsOverlay.WindowManagerSection, "Window Manager" },
            { TranslationKeys.DiagnosticsOverlay.ProcessingSection, "Processing" },

            { TranslationKeys.DiagnosticsOverlay.FrameRateLabel, "{0:F1} FPS" },
            { TranslationKeys.DiagnosticsOverlay.FrameTimeLabel, "Frame Time: {0:F2} ms" },

            { TranslationKeys.DiagnosticsOverlay.TotalFreedLabel, "Total Objects Freed: {0:N0}" },
            { TranslationKeys.DiagnosticsOverlay.TotalCollectionsLabel, "Total Garbage Collections: {0:N0}" },

            { TranslationKeys.DiagnosticsOverlay.WindowsOpenLabel, "Windows Open: {0:N0}" },

            { TranslationKeys.DiagnosticsOverlay.TotalProcessesLabel, "Total Processes: {0:N0}" }
        };
    }
}
