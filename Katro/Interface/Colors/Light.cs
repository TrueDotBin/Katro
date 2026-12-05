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
        public override Color Accent { get; } = Color.FromArgb(0, 45, 153);

        /// <inheritdoc/>
        public override Color Background { get; } = Color.FromArgb(233, 241, 255);

        /// <inheritdoc/>
        public override Color Text { get; } = Color.FromArgb(0, 26, 54);

        /// <inheritdoc/>
        public override Color Primary { get; } = Color.FromArgb(0, 47, 118);

        /// <inheritdoc/>
        public override Color Secondary { get; } = Color.FromArgb(0, 20, 48);
    }
}
