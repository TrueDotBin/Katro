using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Interface.Fonts;
using Katro.Interface.Input;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that stacks other controls.
    /// </summary>
    public sealed class StackPanel : UIControl
    {
        /// <summary>
        /// The controls that should be stacked.
        /// </summary>
        public List<UIControl> Controls { get; set; } = [];

        /// <summary>
        /// The distance between every control.
        /// </summary>
        public int Spacing { get; set; } = 5;

        /// <summary>
        /// The inner spacing.
        /// </summary>
        public int Padding { get; set; } = 5;

        /// <summary>
        /// Whether this stack panel is vertical.
        /// </summary>
        public bool Vertical { get; set; }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            var enabledControls = Controls.Where(c => c.Enabled);

            if (Vertical)
            {
                Width = enabledControls.Max(c => c.Width);
                Height = enabledControls.Sum(c => c.Height) + Spacing * (Controls.Count - 1);

                var currentY = 0;
                foreach (var control in enabledControls.ToList())
                {
                    control.Update(x + Padding, y + currentY);
                    currentY += control.Height + Spacing;
                }
            }
            else
            {
                Width = enabledControls.Sum(c => c.Width) + Spacing * (Controls.Count - 1);
                Height = enabledControls.Max(c => c.Height);

                var currentX = 0;
                foreach (var control in enabledControls.ToList())
                {
                    control.Update(x + currentX, y + Padding);
                    currentX += control.Width + Spacing;
                }
            }
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            var visibleControls = Controls.Where(c => c.Visible);

            if (Vertical)
            {
                Width = visibleControls.Max(c => c.Width);
                Height = visibleControls.Sum(c => c.Height) + Spacing * (Controls.Count - 1);

                var currentY = 0;
                foreach (var control in visibleControls.ToList())
                {
                    control.Draw(canvas, x + Padding, y + currentY);
                    currentY += control.Height + Spacing;
                }
            }
            else
            {
                Width = visibleControls.Sum(c => c.Width) + Spacing * (Controls.Count - 1);
                Height = visibleControls.Max(c => c.Height);

                var currentX = 0;
                foreach (var control in visibleControls.ToList())
                {
                    control.Draw(canvas, x + currentX, y + Padding);
                    currentX += control.Width + Spacing;
                }
            }
        }
    }
}
