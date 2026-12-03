using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Controls;
using Katro.Interface.Input;
using Katro.Interface.Management;
using Katro.Interface.Menu;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface
{
    /// <summary>
    /// A desktop interface component that provides access to applications and useful system functions.
    /// </summary>
    public class Taskbar
    {
        /// <summary>
        /// The height of the taskbar.
        /// </summary>
        public int Height { get; set; } = 40;

        /// <summary>
        /// The taskbar's margin.
        /// </summary>
        public const int Margin = 5;

        private const int Padding = 5;
        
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
            _menu.UpdateMenu(Margin, Margin + Height);
            _startButton.Update();

            if (KeyboardPressManager.Super)
                _menu.Toggle();
        }

        /// <summary>
        /// Draws the taskbar.
        /// </summary>
        public void Draw(Canvas canvas)
        {
            var taskbarRect = new Rectangle(Margin, Margin, canvas.Width - (Margin * 2), Height);

            canvas.DrawFilledRoundedRectangle(PaletteManager.Current.GetColor(ColorRoles.Taskbar), taskbarRect.X,
                taskbarRect.Y, taskbarRect.Width, taskbarRect.Height, Radii.Taskbar);

            var timeString = DateTime.Now.ToString("HH:mm:ss");

            FontManager.DrawString(canvas, FontManager.Inter, timeString, Fonts.FontWeight.Regular,
                PaletteManager.Current.GetColor(ColorRoles.Foreground), 16, HorizontalAlignment.Right,
                VerticalAlignment.Center, taskbarRect, -10);

            _startButton.Draw(canvas);

            _menu.DrawMenu(Margin, Margin + Height, canvas); 
        }
    }
}
