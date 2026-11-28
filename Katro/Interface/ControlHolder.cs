using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// This element holds other controls.
    /// </summary>
    public class ControlHolder
    {
        /// <summary>
        /// The list of controls.
        /// </summary>
        public List<UIControl> Controls { get; set; } = [];

        /// <summary>
        /// Adds a control to this holder.
        /// </summary>
        public void AddControl(UIControl ctrl)
            => Controls.Add(ctrl);

        /// <summary>
        /// Draws every single control.
        /// </summary>
        /// <param name="x">The source X offset.</param>
        /// <param name="y">The source Y offset.</param>
        public void Draw(int x, int y, Canvas canvas)
        {
            foreach (var control in Controls.ToList())
            {
                var absoluteX = control.X + x;
                var absoluteY = control.Y + y;

                if (control.Visible)
                    control.Draw(canvas, absoluteX, absoluteY);
            }
        }

        /// <summary>
        /// Updates every single control.
        /// </summary>
        public void Update(int x, int y)
        {
            foreach (var control in Controls.ToList())
            {
                var absoluteX = control.X + x;
                var absoluteY = control.Y + y;

                if (control.Enabled)
                    control.Update(absoluteX, absoluteY);
            }
        }
    }
}
