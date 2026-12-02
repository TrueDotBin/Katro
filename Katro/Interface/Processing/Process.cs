using Cosmos.Kernel.System.Graphics;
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
        public ProcessState State { get; set; }

        /// <summary>
        /// Associates the window with this process, use this after creating the window and adding its controls.
        /// </summary>
        public void AssociateWindow()
        {
            if (Window is not null)
            {
                WindowManager.Open(Window);
                Window.Process = this;
            }                
        }

        /// <summary>
        /// Updates this process.
        /// </summary>
        public virtual void Update() { }

        /// <summary>
        /// Called when the process is exiting.
        /// </summary>
        public virtual void OnExiting() { }
    }
}
