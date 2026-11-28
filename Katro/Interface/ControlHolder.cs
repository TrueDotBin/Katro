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
        /// Draws every control.
        /// </summary>
        /// <param name="x">The source X offset.</param>
        /// <param name="y">The source Y offset.</param>
        public void Draw(int x, int y, Canvas canvas)
        {
            foreach (var control in Controls)
            {
                var ctrlX = control.X + x;
                var ctrlY = control.Y + y;

                var oldX = control.X;
                var oldY = control.Y;

                control.X = ctrlX;
                control.Y = ctrlY;

                if (control.Visible)
                    control.Draw(canvas);

                control.X = oldX;
                control.Y = oldY;
            }
        }
    }
}
