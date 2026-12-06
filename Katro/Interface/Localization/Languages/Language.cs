using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Localization.Languages
{
    /// <summary>
    /// Base class for all languages.
    /// </summary>
    public abstract class Language
    {
        /// <summary>
        /// The name of this language, e.g., "English" or "Deutsch" (German)
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Translations for each ID, e.g., system.welcome -> "Welcome" (English) or "Willkommen" (German)
        /// </summary>
        public abstract Dictionary<string, string> Translations { get; }
    }
}
