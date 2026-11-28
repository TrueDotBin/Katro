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
            { ColorKeys.Foreground, Color.FromArgb(25, 25, 30) },
            { ColorKeys.WindowTitlebar, Color.FromArgb(245, 240, 240) },
            { ColorKeys.WindowBody, Color.FromArgb(225, 220, 220) },
            { ColorKeys.WindowBorder, Color.FromArgb(155, 150, 155) }
        };
    }
}
