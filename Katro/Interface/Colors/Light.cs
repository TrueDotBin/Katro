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
        public override Color Background { get; } = Color.FromArgb(215, 215, 215);

        /// <inheritdoc/>
        public override Color Foreground { get; } = Color.FromArgb(12, 12, 12);

        /// <inheritdoc/>
        public override Color WindowTitlebar { get; } = Color.FromArgb(162, 162, 162);

        /// <inheritdoc/>
        public override Color WindowBody { get; } = Color.FromArgb(250, 250, 250);

        /// <inheritdoc/>
        public override Color WindowBorder { get; } = Color.FromArgb(193, 193, 193);

        /// <inheritdoc/>
        public override Color Taskbar { get; } = Color.FromArgb(243, 243, 243);
    }
}
