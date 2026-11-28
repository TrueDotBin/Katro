using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Windows
{
    /// <summary>
    /// A window that usually belongs to an app.
    /// </summary>
    public sealed class UIWindow : ControlHolder
    {
        /// <summary>
        /// The data for this window.
        /// </summary>
        public WindowData Data { get; set; }
    }
}
