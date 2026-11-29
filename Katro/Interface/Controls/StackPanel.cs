
using Cosmos.Kernel.System.Graphics;
using Katro.Enums.Interface;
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
        private int _spacing = 5;
        private int _padding = 5;
        private List<UIControl> _controls = [];

        /// <summary>
        /// The controls that should be stacked.
        /// </summary>
        public IReadOnlyList<UIControl> Controls => _controls.AsReadOnly();

        /// <summary>
        /// The distance between every control.
        /// </summary>
        public int Spacing
        {
            get => _spacing;
            set
            {
                _spacing = value;
                CalculateLayout(_controls);
            }
        }

        /// <summary>
        /// The inner spacing.
        /// </summary>
        public int Padding
        {
            get => _padding;
            set
            {
                _padding = value;
                CalculateLayout(_controls);
            }
        }

        /// <summary>
        /// The direction in which controls are arranged.
        /// </summary>
        public Orientation Orientation { get; set; } = Orientation.Horizontal;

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

            switch (Orientation)
            {
                case Orientation.Horizontal:
                    Width = controls.Sum(c => c.Width) + totalSpacing + Padding * 2;
                    Height = controls.Max(c => c.Height) + Padding * 2;

                    break;

                case Orientation.Vertical:
                    Width = controls.Max(c => c.Width) + Padding * 2;
                    Height = controls.Sum(c => c.Height) + totalSpacing + Padding * 2;

                    break;
            }
        }

        private void LayoutControls(List<UIControl> controls, int x, int y, Canvas? canvas = null)
        {
            CalculateLayout(controls);

            int currentPosition = Padding;

            foreach (var control in controls)
            {
                int controlX = Orientation == Orientation.Vertical ? x + Padding : x + currentPosition;
                int controlY = Orientation == Orientation.Vertical ? y + currentPosition : y + Padding;

                if (canvas is null)
                    control.Update(controlX, controlY);
                else
                    control.Draw(canvas, controlX, controlY);

                currentPosition += (Orientation == Orientation.Vertical ? control.Height : control.Width) + Spacing;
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
