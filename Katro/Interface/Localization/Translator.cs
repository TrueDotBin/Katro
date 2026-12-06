using Katro.Constants.Interface;
using Katro.Interface.Localization.Languages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Localization
{
    /// <summary>
    /// Allows Katro to translate its own text into a different language.
    /// </summary>
    public static class Translator
    {
        private static readonly Dictionary<string, Language> _languageIds = new()
        {
            { "en", new English() }
        };

        private static Language _language;

        /// <summary>
        /// The current language ID.
        /// </summary>
        public static string Current
        {
            get => field;
            set
            {
                if (!_languageIds.TryGetValue(value, out var language))
                    throw new InvalidOperationException($"Cannot find language with ID: {value}");

                field = value;
                _language = language;
            }
        }

        static Translator()
        {
            Current = LanguageIds.English;
        }

        /// <summary>
        /// Translates a string to the current language.
        /// </summary>
        public static string T(string key, params object[] args)
        {
            if (_language.Translations.TryGetValue(key, out var translated))
                return string.Format(translated, args);

            return key;
        }
    }
}
