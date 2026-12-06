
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
    public sealed class StackPanel : LayoutControl
    {
        /// <summary>
        /// The distance between every control.
        /// </summary>
        public int Spacing
        {
            get;
            set
            {
                field = value;
                CalculateLayout(Controls);
            }
        }

        /// <summary>
        /// The inner spacing.
        /// </summary>
        public int Padding
        {
            get;
            set
            {
                field = value;
                CalculateLayout(Controls);
            }
        }

        /// <summary>
        /// The direction in which controls are arranged.
        /// </summary>
        public Orientation Orientation { get; set; } = Orientation.Horizontal;

        /// <inheritdoc/>
        protected override void CalculateLayout(List<UIControl> controls)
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

        /// <inheritdoc/>
        protected override void LayoutControls(int x, int y, List<UIControl> controls, Canvas? canvas = null)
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
            base.Update(x, y);

            var controls = GetLayoutControls();
            LayoutControls(x, y, controls);
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            var controls = GetLayoutControls();
            LayoutControls(x, y, controls, canvas);
        }
    }
}
