using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// The application menu.
    /// </summary>
    public class KatroMenu : ControlHolder
    {
        /// <summary>
        /// The width of this menu.
        /// </summary>
        public int Width { get; set; } = 400;

        /// <summary>
        /// The height of this menu.
        /// </summary>
        public int Height { get; set; } = 600;

        /// <summary>
        /// Whether the menu is open.
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// Toggles whether the menu is open.
        /// </summary>
        public void Toggle()
            => IsOpen = !IsOpen;

        /// <summary>
        /// Draws this menu.
        /// </summary>
        public void DrawMenu(int x, int y, Canvas canvas)
        {
            if (!IsOpen)
                return;

            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.WindowBody),
                x, y, Width, Height, Radii.Menu);

            Draw(x, y, canvas);
        }
    }
}
