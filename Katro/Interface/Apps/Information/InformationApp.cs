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
