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
            { ColorRoles.Background, Color.FromArgb(34, 34, 34) },
            { ColorRoles.Foreground, Color.FromArgb(241, 241, 241) },
            { ColorRoles.WindowTitlebar, Color.FromArgb(42, 42, 42) },
            { ColorRoles.WindowBody, Color.FromArgb(28, 28, 28) },
            { ColorRoles.WindowBorder, Color.FromArgb(15, 15, 15) },
            { ColorRoles.Taskbar, Color.FromArgb(64, 64, 64) }
        };
    }
}
