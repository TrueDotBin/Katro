using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Colors;
using Katro.Interface.Fonts;
using Katro.Interface.Management;
using Katro.Interface.Text;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that can be checked or unchecked.
    /// </summary>
    public sealed class CheckBox : UIControl
    {
        /// <summary>
        /// The settings for the label.
        /// </summary>
        public LabelSettings LabelSettings { get; set; }

        /// <summary>
        /// Whether this check box is checked.
        /// </summary>
        public bool Checked { get; private set; }

        /// <summary>
        /// The text of this check box's label.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets the action that should be fired when the check box's state changes.
        /// </summary>
        public Action<bool>? CheckedChanged { get; set; }

        private const int BoxMargin = 5;
        private int _boxSize;

        public CheckBox(string text, FontFamily font, int size = FontSizes.Normal, FontWeight weight = FontWeight.Regular, bool initialState = false)
        {
            Text = text;
            Checked = initialState;
            LabelSettings = new(font, weight, size);

            var measure = FontManager.Measure(text, LabelSettings.Font, LabelSettings.Weight, LabelSettings.FontSize);
            
            Height = measure.Height;
            Width = measure.Height + BoxMargin + measure.Width;
            _boxSize = measure.Height;
        }

        /// <inheritdoc/>
        public override void Draw(Canvas canvas, int x, int y)
        {
            var color = Color.White;

            if (!Checked)
                color = Color.Black;

            canvas.DrawFilledRoundedRectangle(color, x, y, _boxSize, _boxSize, Radii.CheckBox);
            FontManager.DrawString(canvas, LabelSettings.Font, Text, LabelSettings.Weight, LabelSettings.Color, LabelSettings.FontSize,
                HorizontalAlignment.Right, VerticalAlignment.Center, Bounds);
        }

        /// <inheritdoc/>
        public override void OnClick()
        {
            Checked = !Checked;
            CheckedChanged?.Invoke(Checked);
        }
    }
}
