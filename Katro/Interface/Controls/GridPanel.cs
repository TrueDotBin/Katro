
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
    public sealed class GridPanel : UIControl
    {
        private int _spacing = 5;
        private int _padding = 5;
        private int _cellWidth = 100;
        private int _cellHeight = 100;
        private int _cols = 2;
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
        /// The width of each cell.
        /// </summary>
        public int CellWidth
        {
            get => _cellWidth;
            set
            {
                _cellWidth = value;
                CalculateLayout(_controls);
            }
        }

        /// <summary>
        /// The height of each cell.
        /// </summary>
        public int CellHeight
        {
            get => _cellHeight;
            set
            {
                _cellHeight = value;
                CalculateLayout(_controls);
            }
        }

        /// <summary>
        /// The amount of columns in this grid.
        /// </summary>
        public int Columns
        {
            get => _cols;
            set
            {
                _cols = value;
                CalculateLayout(_controls);
            }
        }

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

        private void CalculateLayout(List<UIControl> controls)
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

        private List<UIControl> GetLayoutControls()
            => _controls.Where(c => c.Visible).ToList();

        private void LayoutControls(int x, int y, List<UIControl> controls, Canvas? canvas = null)
        {
            if (Columns <= 0)
                return;

            CalculateLayout(controls);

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
