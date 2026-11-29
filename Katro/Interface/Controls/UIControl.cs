using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// Base class for all UI controls.
    /// </summary>
    public abstract class UIControl
    {
        /// <summary>
        /// The X position of this control.
        /// </summary>
        public int X { get; set; }
        
        /// <summary>
        /// The Y position of this control.
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// The width of this control.
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// The height of this control.
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Whether this control should be drawn.
        /// </summary>
        public bool Visible { get; set; } = true;

        /// <summary>
        /// Whether this control can be interacted with.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Draws the control.
        /// </summary>
        public virtual void Draw(Canvas canvas, int x, int y) { }

        /// <summary>
        /// Draws the control.
        /// </summary>
        public void Draw(Canvas canvas)
            => Draw(canvas, X, Y);

        /// <summary>
        /// Updates the control.
        /// </summary>
        public virtual void Update(int x, int y) { }

        /// <summary>
        /// Updates the control.
        /// </summary>
        public void Update()
            => Update(X, Y);
    }
}
