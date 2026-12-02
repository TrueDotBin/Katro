using Katro.Interface.Controls;
using Katro.Interface.Management;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Dialogs
{
    /// <summary>
    /// A dialog that displays a message to the user.
    /// </summary>
    public sealed class MessageDialog : UIWindow
    {
        /// <summary>
        /// The action that gets fired when a button is pressed.
        /// </summary>
        public Action<int>? OnButton { get; set; }

        private const int WidthPadding = 100;
        private const int HeightPadding = 50;
        private const int ButtonRowMargin = 30;

        internal MessageDialog(string title, string message, params string[] buttons)
        {
            Data.Position.Mode = Enums.Interface.WindowPositionMode.Center;
            Data.Title = title;

            var msgLabel = new Label(message, FontManager.Inter)
            {
                X = 10,
                Y = 10
            };

            AddControl(msgLabel);

            var buttonRow = new StackPanel()
            {
                X = 10,
                Spacing = 5
            };

            for (int i = 0; i < buttons.Length; i++)
            {
                var buttonText = buttons[i];

                var index = i;
                var button = new Button(buttonText, FontManager.Inter, () =>
                {
                    OnButton?.Invoke(index);
                }, weight: Fonts.FontWeight.Bold);

                buttonRow.AddControl(button);
            }

            AddControl(buttonRow);

            Data.Width = Math.Max(msgLabel.Width, buttonRow.Width) + WidthPadding;
            Data.Height = msgLabel.Height + buttonRow.Height + HeightPadding;

            buttonRow.Y = Data.Height - buttonRow.Height - ButtonRowMargin;

            WindowManager.RecalculatePosition(this);
        }

        /// <summary>
        /// Shows a message dialog.
        /// </summary>
        public static void Show(string title, string text, Action<int> onButton, params string[] buttons)
        {
            var dialog = new MessageDialog(title, text, buttons);

            dialog.OnButton += (index) =>
            {
                onButton.Invoke(index);
                WindowManager.Close(dialog);
            };

            WindowManager.Open(dialog);
        }
    }
}
