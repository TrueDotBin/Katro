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
            { ColorRoles.Background, Color.FromArgb(215, 215, 215) },
            { ColorRoles.Foreground, Color.FromArgb(12, 12, 12) },
            { ColorRoles.WindowTitlebar, Color.FromArgb(162, 162, 162) },
            { ColorRoles.WindowBody, Color.FromArgb(250, 250, 250) },
            { ColorRoles.WindowBorder, Color.FromArgb(193, 193, 193) },
            { ColorRoles.Taskbar, Color.FromArgb(243, 243, 243) }
        };
    }
}
