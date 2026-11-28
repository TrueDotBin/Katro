using Katro.Constants.Interface;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface.Colors
{
    /// <summary>
    /// A light theme.
    /// </summary>
    public sealed class Light : ColorPalette
    {
        /// <inheritdoc/>
        public override string Name { get; } = "Katro Light";

        /// <inheritdoc/>
        public override Dictionary<string, Color> Colors { get; } = new()
        {
            { ColorKeys.Foreground, Color.FromArgb(8, 8, 8) }
        };
    }
}
