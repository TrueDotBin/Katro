
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Rendering3D;
using Katro.Enums.Interface;
using Katro.Interface.Management;
using System.Collections.Generic;
using System.Linq;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that places controls in a grid.
    /// </summary>
    public sealed class GridPanel : LayoutControl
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
        /// The width of each cell.
        /// </summary>
        public int CellWidth
        {
            get;
            set
            {
                field = value;
                CalculateLayout(Controls);
            }
        }

        /// <summary>
        /// The height of each cell.
        /// </summary>
        public int CellHeight
        {
            get;
            set
            {
                field = value;
                CalculateLayout(Controls);
            }
        }

        /// <summary>
        /// The amount of columns in this grid.
        /// </summary>
        public int Columns
        {
            get;
            set
            {
                field = value;
                CalculateLayout(Controls);
            }
        }

        /// <inheritdoc/>
        protected override void CalculateLayout(List<UIControl> controls)
        {
            if (controls.Count == 0 || Columns <= 0)
            {
                Width = 0;
                Height = 0;
                return;
            }

            var rows = (int)Math.Ceiling((double)controls.Count / Columns);

            Width = (Columns * CellWidth) + ((Columns - 1) * Spacing) + (Padding * 2);
            Height = (rows * CellHeight) + ((rows - 1) * Spacing) + (Padding * 2);
        }

        /// <inheritdoc/>
        protected override void LayoutControls(int x, int y, List<UIControl> controls, Canvas? canvas = null)
        {
            if (Columns <= 0)
                return;

            CalculateLayout(Controls);

            for (int i = 0; i < controls.Count; i++)
            {
                var column = i % Columns;
                var row = i / Columns;

                var ctrlX = x + Padding + column * (CellWidth + Spacing);
                var ctrlY = y + Padding + row * (CellHeight + Spacing);

                var control = controls[i];

                if (canvas is not null)
                    control.Draw(canvas, ctrlX, ctrlY);
                else
                    control.Update(ctrlX, ctrlY);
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
