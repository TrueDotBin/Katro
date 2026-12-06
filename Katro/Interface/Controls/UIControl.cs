using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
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

        /// <summary>
        /// Whether this control is focused.
        /// </summary>
        public bool IsFocused { get; internal set; }

        /// <summary>
        /// The event that gets fired when this control requests focus.
        /// </summary>
        public event Action<UIControl>? OnFocusRequested;

        /// <summary>
        /// Whether this control can "steal" focus from another control.
        /// </summary>
        public virtual bool CanFocus { get; } = false;

        /// <summary>
        /// Whether this control can be scrolled on.
        /// </summary>
        public virtual bool CanScroll { get; } = false;

        /// <summary>
        /// The parent control holder.
        /// </summary>
        public ControlHolder? Parent
        {
            get => field;
            set
            {
                if (field == value)
                    return;

                var oldParent = field;
                field = value;

                OnParentChanged(oldParent, value);
            }
        }

        private bool _wasMouseOver;

        /// <summary>
        /// Tells the UI control to focus on this control.
        /// </summary>
        public void RequestFocus()
            => OnFocusRequested?.Invoke(this);

        /// <summary>
        /// Stops focusing on this control.
        /// </summary>
        public void RemoveFocus()
        {
            IsFocused = false;
            Parent = null;
        }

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

            if (isMouseOver)
            {
                if (!_wasMouseOver)
                    OnMouseEnter();

                if (MouseButtonManager.LeftButton.Held)
                    OnMouseDown();

                if (MouseButtonManager.LeftButton.Pressed)
                {
                    OnClick();

                    if (CanFocus)
                        RequestFocus();
                }

                if (MouseButtonManager.LeftButton.Released)
                    OnMouseUp();

                if (CanScroll)
                {
                    var scrollDelta = MouseManager.ScrollDelta;
                    if (scrollDelta != 0)
                    {
                        OnMouseWheel(scrollDelta);
                        MouseManager.ResetScrollDelta();
                    }
                }
            }

            if (!isMouseOver)
            {
                if (_wasMouseOver)
                    OnMouseLeave();

                if (MouseButtonManager.LeftButton.Pressed)
                {
                    OnClickOutside();

                    if (CanFocus)
                        RemoveFocus();
                }
            }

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

        /// <summary>
        /// Called when the user has started using the mouse wheel.
        /// </summary>
        public virtual void OnMouseWheel(int delta) { }

        /// <summary>
        /// Called when the user presses a key.
        /// </summary>
        public virtual void OnKey(KeyEvent info) { }

        /// <summary>
        /// Called when this control's parent changes.
        /// </summary>
        protected virtual void OnParentChanged(ControlHolder? oldParent, ControlHolder? newParent) { }
    }
}
