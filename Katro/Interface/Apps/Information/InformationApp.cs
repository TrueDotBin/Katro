using Katro.Interface.Processing;
using System;
using System.Collections.Generic;
using System.Text;
using Katro.Interface.Windows;
using Katro.Interface.Controls;
using Katro.Enums.Interface;
using Katro.Interface.Management;
using Katro.Users;
using Katro.Interface.Colors;
using Katro.Interface.Icons;

namespace Katro.Interface.Apps.Information
{
    /// <summary>
    /// An app that displays information about the system.
    /// </summary>
    public sealed class InformationApp : App
    {
        public InformationApp() : base("About...", IconManager.InfoApp, () => new InformationProcess()) { }
    }
}
