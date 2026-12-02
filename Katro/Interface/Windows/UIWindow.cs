using Katro.Interface.Processing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// A window that usually belongs to an app.
    /// </summary>
    public class UIWindow : ControlHolder
    {
        /// <summary>
        /// The data for this window.
        /// </summary>
        public WindowData Data { get; set; } = new("", 0, 0, new());

        /// <summary>
        /// The process that owns this window.
        /// </summary>
        public Process? Process { get; set; }
    }
}
