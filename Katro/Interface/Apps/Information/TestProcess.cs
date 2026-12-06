using Katro.Constants.Interface;
using Katro.Interface.Controls;
using Katro.Interface.Dialogs;
using Katro.Interface.Icons;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;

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

            var textBox = new TextBox(FontManager.Inter, 125, placeholder: "Text Box");

            var scrollTestPanel = new StackPanel()
            {
                Orientation = Enums.Interface.Orientation.Vertical,
                Spacing = 5
            };

            scrollTestPanel.AddControl(new Label("Tip: Start using your scroll wheel!", FontManager.Inter, FontSizes.Heading));
            scrollTestPanel.AddControl(new Label("Large label", FontManager.Inter, FontSizes.Large));
            scrollTestPanel.AddControl(new Label("Medium label", FontManager.Inter, FontSizes.Medium));
            scrollTestPanel.AddControl(new Label("Normal label", FontManager.Inter, FontSizes.Normal));
            scrollTestPanel.AddControl(new Label("Small label", FontManager.Inter, FontSizes.Small));

            for (int i = 0; i < 20; i++)
                scrollTestPanel.AddControl(new Label($"Label #{i + 1}", FontManager.Inter, FontSizes.Medium));

            var scrollViewer = new ScrollViewer(200, 50, scrollTestPanel);

            var lineBox = new LineBox(FontManager.Inter, 70, 70, placeholder: "Line Box");

            stackPanel.AddControl(label);
            stackPanel.AddControl(button);
            stackPanel.AddControl(checkBox);
            stackPanel.AddControl(imageBox);
            stackPanel.AddControl(textBox);
            stackPanel.AddControl(scrollViewer);
            stackPanel.AddControl(lineBox);

            Window.AddControl(stackPanel);

            AssociateWindow();
            WindowManager.RecalculatePosition(Window);
        }
    }
}
