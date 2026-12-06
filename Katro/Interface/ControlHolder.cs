using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Timers;
using Katro.Interface.Controls;
using Katro.Interface.Input;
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

        private UIControl? _focus;

        /// <summary>
        /// Adds a control to this holder.
        /// </summary>
        public void AddControl(UIControl ctrl)
        {
            Controls.Add(ctrl);
            ctrl.Parent = this;
            ctrl.OnFocusRequested += SetFocus;
        }

        private bool ContainsControl(UIControl control)
        {
            foreach (var child in Controls)
            {
                if (child == control)
                    return true;

                if (child is LayoutControl layout &&
                    layout.HasControl(control))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Sets the provided control as the current focus.
        /// </summary>
        public void SetFocus(UIControl? control)
        {
            if (control is not null && (!ContainsControl(control) ||
                !control.CanFocus || !control.Enabled || !control.Visible))
                return;

            if (_focus == control)
                return;

            _focus?.IsFocused = false;
            _focus = control;
            _focus?.IsFocused = true;
        }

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

            if (_focus is not null && _focus.Enabled && _focus.Visible)
            {
                foreach (var info in KeyboardPressManager.Events)
                    _focus.OnKey(info);
            }
        }
    }
}
