using Katro.Constants.Interface;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// A dark theme.
    /// </summary>
    public sealed class Dark : ColorPalette
    {
        /// <inheritdoc/>
        public override string Name { get; } = "Katro Dark";

        /// <inheritdoc/>
        public override Dictionary<string, Color> Colors { get; } = new()
        {
            { ColorKeys.Foreground, Color.FromArgb(225, 225, 225) }
        };
    }
}
