using Cosmos.Kernel.System.Graphics.Fonts;

namespace Katro.Interface.Fonts
{
    /// <summary>
    /// Helper class for storing multiple fonts.
    /// </summary>
    public class FontFamily(string name, Dictionary<FontWeight, TrueTypeFont> fonts)
    {
        /// <summary>
        /// The name of this family, e.g., Inter.
        /// </summary>
        public string FamilyName { get; } = name;

        /// <summary>
        /// The list of fonts to use for the font weights.
        /// </summary>
        public Dictionary<FontWeight, TrueTypeFont> Fonts { get; } = fonts;
    }
}
