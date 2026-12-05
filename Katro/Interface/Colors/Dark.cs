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
        public override Color Background { get; } = Color.FromArgb(34, 34, 34);

        /// <inheritdoc/>
        public override Color Foreground { get; } = Color.FromArgb(241, 241, 241);

        /// <inheritdoc/>
        public override Color WindowTitlebar { get; } = Color.FromArgb(42, 42, 42);

        /// <inheritdoc/>
        public override Color WindowBody { get; } = Color.FromArgb(28, 28, 28);
        
        /// <inheritdoc/>
        public override Color WindowBorder { get; } = Color.FromArgb(15, 15, 15);

        /// <inheritdoc/>
        public override Color Taskbar { get; } = Color.FromArgb(64, 64, 64);
    }
}
