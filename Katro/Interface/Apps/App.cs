using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Processing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Apps
{
    /// <summary>
    /// A built-in Katro application.
    /// </summary>
    public class App(string name, Image icon, Func<Process> factory)
    {
        /// <summary>
        /// The name of this application.
        /// </summary>
        public string Name { get; } = name;

        /// <summary>
        /// The icon of this application.
        /// </summary>
        public Image Icon { get; } = icon;

        /// <summary>
        /// Launches the process.
        /// </summary>
        public Process Launch()
        {
            var proc = factory();
            ProcessManager.Start(proc);

            return proc;
        }
    }
}
