using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Processing
{
    /// <summary>
    /// A state of a process (e.g., whether it is running)
    /// </summary>
    public enum ProcessState
    {
        /// <summary>
        /// This process is running.
        /// </summary>
        Running,

        /// <summary>
        /// This process is paused.
        /// </summary>
        Suspended,

        /// <summary>
        /// This process is being terminated.
        /// </summary>
        Exited
    }
}
