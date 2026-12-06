using Katro.Constants.Interface;
using Katro.Interface.Icons;
using Katro.Interface.Localization;

namespace Katro.Interface.Apps.Information
{
    /// <summary>
    /// An app that displays information about the system.
    /// </summary>
    public sealed class InformationApp : App
    {
        public InformationApp() : base(Translator.T(TranslationKeys.Info.AppName), IconManager.InfoApp,
            () => new InformationProcess()) { }
    }
}
