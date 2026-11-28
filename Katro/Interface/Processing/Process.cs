using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Management;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Processing
{
    /// <summary>
    /// A process running in Katro.
    /// </summary>
    public class Process
    {
        /// <summary>
        /// The ID of this process.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The associated window.
        /// </summary>
        public UIWindow? Window { get; set; }

        /// <summary>
        /// The current state of this process.
        /// </summary>
        public ProcessState State { get; set; } = ProcessState.Running;

        /// <summary>
        /// Starts a new process.
        /// </summary>
        public Process()
        {
            if (Window is not null)
                WindowManager.Windows.Add(Window);
        }

        /// <summary>
        /// Updates this process.
        /// </summary>
        public virtual void Update() { }
    }
}
