using Katro.Constants.Interface;
using Katro.Interface.Dialogs;
using Katro.Interface.Localization;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using Katro.Output;
using Katro.Power;
using TrueDotBin.CosmosUtils.Logging;

namespace Katro.Interface.Menu
{
    /// <summary>
    /// The actions that get executed when clicking certain buttons.
    /// </summary>
    public static class MenuActions
    {
        /// <summary>
        /// Asks the user if they want to restart the device.
        /// </summary>
        public static void Reboot(KatroMenu menu)
        {
            menu.IsOpen = false;

            MessageDialog.Show(Translator.T(TranslationKeys.Dialogs.QuestionTitle), Translator.T(TranslationKeys.Dialogs.Reboot), (index) =>
            {
                if (index == 0)
                    PowerManager.Reboot();
            }, Translator.T(TranslationKeys.Dialogs.YesButton), Translator.T(TranslationKeys.Dialogs.NoButton));
        }

        /// <summary>
        /// Asks the user if they want to power off the device.
        /// </summary>
        public static void Shutdown(KatroMenu menu)
        {
            menu.IsOpen = false;

            MessageDialog.Show(Translator.T(TranslationKeys.Dialogs.QuestionTitle), Translator.T(TranslationKeys.Dialogs.Shutdown), (index) =>
            {
                if (index == 0)
                    PowerManager.Shutdown();

                if (index == 2)
                {
                    Terminal.Clear();
                    DesktopManager.GetDesktop()?.Display.Clear();

                    DesktopManager.Logger.Log(LogLevel.Info, "Terminating all running processes");
                    foreach (var process in ProcessManager.Processes)
                    {
                        ProcessManager.Terminate(process);
                    }

                    DesktopManager.Logger.Log(LogLevel.Info, "Closing all open windows");
                    foreach (var window in WindowManager.GetWindows())
                    {
                        WindowManager.Close(window);
                    }

                    DesktopManager.Logger.Log(LogLevel.Info, "Stopping the desktop");
                    DesktopManager.Stop();
                }
            }, Translator.T(TranslationKeys.Dialogs.YesButton), Translator.T(TranslationKeys.Dialogs.NoButton),
            Translator.T(TranslationKeys.Dialogs.BackToCliModeButton));
        }
    }
}
