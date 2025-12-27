using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace rpm.Helpers
{
    public static class Prompt
    {
        public static string ShowDialog(string text, string title, string defaultValue = "")
        {
            var window = new Window
            {
                Title = title,
                Width = 400,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            var grid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var label = new TextBlock { Text = text, Margin = new Thickness(0, 0, 0, 10) };
            var textBox = new TextBox { Text = defaultValue, Margin = new Thickness(0, 0, 0, 10) };
            var button = new Button { Content = "ОК", Width = 80 };

            Grid.SetRow(label, 0);
            Grid.SetRow(textBox, 1);
            Grid.SetRow(button, 2);

            // Вот правильная строчка — кнопка прижата вправо
            button.HorizontalAlignment = HorizontalAlignment.Right;

            button.Click += (s, e) => window.DialogResult = true;

            grid.Children.Add(label);
            grid.Children.Add(textBox);
            grid.Children.Add(button);

            window.Content = grid;

            return window.ShowDialog() == true ? textBox.Text : defaultValue;
        }
    }
}
