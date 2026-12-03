using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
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
        /// The bounds of this control.
        /// </summary>
        public Rectangle Bounds { get; private set; } = new();

        private bool _wasMouseOver;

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
        public virtual void Update(int x, int y)
        {
            Bounds = new(x, y, Width, Height);

            var isMouseOver = MouseCollisionManager.IsColliding(Bounds);

            if (isMouseOver && !_wasMouseOver)
                OnMouseEnter();

            if (!isMouseOver && _wasMouseOver)
                OnMouseLeave();

            if (isMouseOver && MouseButtonManager.LeftButton.Held)
                OnMouseDown();

            if (MouseButtonManager.LeftButton.Released)
                OnMouseUp();

            if (isMouseOver && MouseButtonManager.LeftButton.Pressed)
                OnClick();

            if (!isMouseOver && MouseButtonManager.LeftButton.Pressed)
                OnClickOutside();

            _wasMouseOver = isMouseOver;
        }

        /// <summary>
        /// Updates the control.
        /// </summary>
        public void Update()
            => Update(X, Y);

        /// <summary>
        /// Called when the user has clicked on this control.
        /// </summary>
        public virtual void OnClick() { }

        /// <summary>
        /// Called when the user has clicked outside of this control.
        /// </summary>
        public virtual void OnClickOutside() { }

        /// <summary>
        /// Called when the user has hovered over this control.
        /// </summary>
        public virtual void OnMouseEnter() { }

        /// <summary>
        /// Called when the user has stopped hovering over this control.
        /// </summary>
        public virtual void OnMouseLeave() { }

        /// <summary>
        /// Called when the user started holding the mouse button.
        /// </summary>
        public virtual void OnMouseDown() { }

        /// <summary>
        /// Called when the user has stopped holding the mouse button.
        /// </summary>
        public virtual void OnMouseUp() { }
    }
}
