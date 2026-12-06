using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// Base class for all layout controls (grid panel, stack panel, etc.)
    /// </summary>
    public abstract class LayoutControl : UIControl
    {
        /// <summary>
        /// The list of controls.
        /// </summary>
        protected List<UIControl> Controls { get; set; } = [];

        /// <summary>
        /// Calculates the width and height of this layout control.
        /// </summary>
        protected abstract void CalculateLayout(List<UIControl> controls);

        /// <summary>
        /// Places the controls in the appropriate positions.
        /// </summary>
        protected abstract void LayoutControls(int x, int y, List<UIControl> controls, Canvas canvas);

        /// <summary>
        /// Gets all visible controls.
        /// </summary>
        protected List<UIControl> GetLayoutControls()
            => Controls.Where(c => c.Visible).ToList();

        /// <inheritdoc/>
        protected override void OnParentChanged(ControlHolder? oldParent, ControlHolder? newParent)
        {
            foreach (var control in Controls)
            {
                if (oldParent is not null)
                    control.OnFocusRequested -= oldParent.SetFocus;

                control.Parent = newParent;

                if (newParent is not null)
                    control.OnFocusRequested += newParent.SetFocus;
            }
        }

        /// <summary>
        /// Determines whether a control is available in this layout control.
        /// </summary>
        public bool HasControl(UIControl control)
        {
            foreach (var child in Controls)
            {
                if (child == control)
                    return true;

                if (child is LayoutControl layout && layout.HasControl(control))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Adds a control.
        /// </summary>
        public void AddControl(UIControl control)
        {
            Controls.Add(control);

            if (Parent is not null)
            {
                control.Parent = Parent;
                control.OnFocusRequested += Parent.SetFocus;
            }

            CalculateLayout(Controls);
        }

        /// <summary>
        /// Removes a control.
        /// </summary>
        public void RemoveControl(UIControl control)
        {
            Controls.Remove(control);

            if (Parent is not null)
            {
                control.OnFocusRequested -= Parent.SetFocus;
                control.Parent = null;
            }

            CalculateLayout(Controls);
        }
    }
}
