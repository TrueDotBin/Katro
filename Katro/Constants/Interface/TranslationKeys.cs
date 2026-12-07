namespace Katro.Constants.Interface
{
    /// <summary>
    /// Each translation key in the following format; "(namespace).*"
    /// </summary>
    public static class TranslationKeys
    {
        public static class Info
        {
            public const string AppName = "info.name";
            public const string AppTitle = "info.title";
            public const string Heading = "info.heading";

            public const string SystemSection = "info.section.system";
            public const string UserSection = "info.section.user";
            public const string DisplaySection = "info.section.display";
            public const string AppearanceSection = "info.section.appearance";
            
            public const string VersionField = "info.field.version";
            public const string DeveloperField = "info.field.developer";
            public const string DevelopedWithField = "info.field.developed_with";
            
            public const string UsernameField = "info.field.username";
            public const string HomeDirField = "info.field.home_directory";
            public const string UserCountField = "info.field.users";
            
            public const string ResolutionField = "info.field.resolution";
            public const string RefreshRateField = "info.field.refresh_rate";
            
            public const string ThemeField = "info.field.theme";
        }
        
        public static class Dialogs
        {
            public const string ErrorTitle = "dialog.error";
            public const string WarningTitle = "dialog.warning";
            public const string InfoTitle = "dialog.info";
            public const string QuestionTitle = "dialog.question";

            public const string FailedToGetDesktop = "dialog.error.get_desktop";
            public const string Reboot = "dialog.question.reboot";
            public const string Shutdown = "dialog.question.shutdown";

            public const string OkButton = "dialog.button.ok";
            public const string CancelButton = "dialog.button.cancel";
            public const string YesButton = "dialog.button.yes";
            public const string NoButton = "dialog.button.no";
            public const string BackToCliModeButton = "dialog.button.back_to_cli";
        }

        public static class DiagnosticsOverlay
        {
            public const string RenderingSection = "diagnostics.section.rendering";
            public const string MemorySection = "diagnostics.section.memory";
            public const string WindowManagerSection = "diagnostics.section.wm";
            public const string ProcessingSection = "diagnostics.section.processing";

            public const string FrameRateLabel = "diagnostics.label.framerate";
            public const string FrameTimeLabel = "diagnostics.label.frametime";
            public const string TotalFreedLabel = "diagnostics.label.total_freed";
            public const string TotalCollectionsLabel = "diagnostics.label.total_collections";
            public const string WindowsOpenLabel = "diagnostics.label.windows_open";
            public const string TotalProcessesLabel = "diagnostics.label.total_processes";
        }

        public static class LanguageNames
        {
            public const string English = "language.english";
            public const string Polish = "language.polish";
        }
    }
}
