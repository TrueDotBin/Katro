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
        public override Color Accent { get; } = Color.FromArgb(0, 123, 255);

        /// <inheritdoc/>
        public override Color Background { get; } = Color.FromArgb(22, 28, 40);

        /// <inheritdoc/>
        public override Color Text { get; } = Color.FromArgb(225, 233, 242);

        /// <inheritdoc/>
        public override Color Primary { get; } = Color.FromArgb(7, 111, 229);

        /// <inheritdoc/>
        public override Color Secondary { get; } = Color.FromArgb(0, 89, 141);
    }
}
