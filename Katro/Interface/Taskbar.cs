using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Controls;
using Katro.Interface.Management;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface
{
    /// <summary>
    /// A desktop interface component that provides access to applications and useful system functions.
    /// </summary>
    public class Taskbar
    {
        private const int Margin = 5;
        private const int Padding = 5;
        private const int Height = 40;
        private const int MenuMargin = 15;

        private Button _startButton;
        private KatroMenu _menu;

        public Taskbar()
        {
            _menu = new();

            _startButton = new("Katro", FontManager.Inter, _menu.Toggle, 24, Fonts.FontWeight.Bold)
            {
                X = Margin + Padding
            };

            _startButton.Y = ((Height - _startButton.Height) / 2) + Margin;
        }

        /// <summary>
        /// Updates the taskbar.
        /// </summary>
        public void Update()
        {
            _menu.Update(Margin, Margin + Height + MenuMargin);
            _startButton.Update();
        }

        /// <summary>
        /// Draws the taskbar.
        /// </summary>
        public void Draw(Canvas canvas)
        {
            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.Taskbar), Margin,
                Margin, canvas.Width - (Margin * 2), Height, Radii.Taskbar);

            _startButton.Draw(canvas);

            _menu.DrawMenu(Margin, Margin + Height + MenuMargin, canvas); 
        }
    }
}
