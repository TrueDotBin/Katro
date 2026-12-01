using Katro.Interface.Dialogs;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Power;
using System;
using System.Collections.Generic;
using System.Text;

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

            MessageDialog.Show("Reboot", "Are you sure you want to reboot?", (index) =>
            {
                if (index == 0)
                    PowerManager.Reboot();
            }, "Yes", "No");
        }

        /// <summary>
        /// Asks the user if they want to power off the device.
        /// </summary>
        public static void Shutdown(KatroMenu menu)
        {
            menu.IsOpen = false;

            MessageDialog.Show("Shutdown", "Are you sure you want to shutdown?", (index) =>
            {
                if (index == 0)
                    PowerManager.Shutdown();
            }, "Yes", "No");
        }

        /// <summary>
        /// Starts a process.
        /// </summary>
        public static void Start(KatroMenu menu, Process process)
        {
            menu.IsOpen = false;
            ProcessManager.Start(process);
        }
    }
}
