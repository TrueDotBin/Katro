using Katro.Interface.Controls;
using Katro.Interface.Dialogs;
using Katro.Interface.Icons;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Apps.Information
{
    /// <summary>
    /// A process that tests controls.
    /// </summary>
    public sealed class TestProcess : Process
    {
        private int _score;
        private const int Margin = 10;

        public TestProcess()
        {
            Window = new()
            {
                Data = new("UI Control Test", 200, 400, new(Enums.Interface.WindowPositionMode.Manual, 50, 100))
            };

            var stackPanel = new StackPanel()
            {
                X = Margin,
                Y = Margin,
                Width = Window.Data.Width - (Margin * 2),
                Height = Window.Data.Height - (Margin * 2),
                Orientation = Enums.Interface.Orientation.Vertical,
                Spacing = 10
            };

            var label = new Label($"Score: {_score}", FontManager.Inter);
            var button = new Button("Click me!", FontManager.Inter, () =>
            {
                label.Text = $"Score: {++_score}";
            });

            var checkBox = new CheckBox("Check or uncheck me!", FontManager.Inter);
            checkBox.CheckedChanged += (state) =>
            {
                if (!state)
                    MessageDialog.Show("Unchecked", "You have unchecked me!", (_) => { }, "OK");
                else
                    MessageDialog.Show("Checked", "You have checked me!", (_) => { }, "OK");
            };

            var imageBox = new ImageBox(IconManager.File, 64, 64);
            imageBox.Clicked += () =>
            {
                label.Text = $"Score: {--_score}";
            };

            var textBox = new TextBox(FontManager.Inter, 200, placeholder: "Text Box");

            stackPanel.AddControl(label);
            stackPanel.AddControl(button);
            stackPanel.AddControl(checkBox);
            stackPanel.AddControl(imageBox);
            stackPanel.AddControl(textBox);

            Window.AddControl(stackPanel);

            AssociateWindow();
            WindowManager.RecalculatePosition(Window);
        }
    }
}
