
using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Management;
using System.Collections.Generic;
using System.Linq;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that stacks other controls.
    /// </summary>
    public sealed class StackPanel : UIControl
    {
        private List<UIControl> _controls = [];

        /// <summary>
        /// The controls that should be stacked.
        /// </summary>
        public IReadOnlyList<UIControl> Controls => _controls.AsReadOnly();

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

        /// <summary>
        /// Adds a control.
        /// </summary>
        public void AddControl(UIControl control)
        {
            _controls.Add(control);
            CalculateLayout(_controls);
        }

        /// <summary>
        /// Removes a control.
        /// </summary>
        public void RemoveControl(UIControl control)
        {
            _controls.Remove(control);
            CalculateLayout(_controls);
        }

        private List<UIControl> GetLayoutControls()
            => _controls.Where(c => c.Visible).ToList();

        private void CalculateLayout(List<UIControl> controls)
        {
            if (controls.Count == 0)
            {
                Width = 0;
                Height = 0;
                return;
            }

            int totalSpacing = Spacing * (controls.Count - 1);

            if (Vertical)
            {
                Width = controls.Max(c => c.Width) + Padding * 2;
                Height = controls.Sum(c => c.Height)
                    + totalSpacing + Padding * 2;
            }
            else
            {
                Width = controls.Sum(c => c.Width)
                    + totalSpacing + Padding * 2;
                Height = controls.Max(c => c.Height) + Padding * 2;
            }
        }

        private void LayoutControls(List<UIControl> controls, int x, int y, Canvas? canvas = null)
        {
            CalculateLayout(controls);

            int currentPosition = Padding;

            foreach (var control in controls)
            {
                int controlX = Vertical ? x + Padding : x + currentPosition;
                int controlY = Vertical ? y + currentPosition : y + Padding;

                if (canvas is null)
                    control.Update(controlX, controlY);
                else
                    control.Draw(canvas, controlX, controlY);

                currentPosition += (Vertical
                    ? control.Height
                    : control.Width) + Spacing;
            }
        }

        /// <inheritdoc/>
        public override void Update(int x, int y)
        {
            var controls = GetLayoutControls();
            LayoutControls(controls.Where(c => c.Enabled).ToList(), x, y);
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            var controls = GetLayoutControls();
            LayoutControls(controls, x, y, canvas);
        }
    }
}
