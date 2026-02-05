using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace isrpo_wpf
{
    public partial class MainWindow : Window
    {
        private int clickCount = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void actionButton_Click(object sender, RoutedEventArgs e)
        {
            clickCount++;

            string inputText = inputTextBox.Text;

            if (string.IsNullOrWhiteSpace(inputText))
            {
                resultTextBox.Text = "Пожалуйста, введите текст в поле выше!";
                resultTextBox.Foreground = Brushes.Red;
            }
            else
            {
                string processedText = inputText.ToUpper();

                resultTextBox.Text = $"Результат: {processedText}";
                resultTextBox.Foreground = Brushes.Black;

                actionButton.Content = $"Нажато {clickCount} раз!";

                MessageBox.Show($"Вы ввели: {inputText}\nОбработано: {processedText}",
                                "Обработка текста",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
        }

        private void inputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string currentText = inputTextBox.Text;
            int textLength = currentText.Length;

            this.Title = $"Главное окно | Символов: {textLength}";

            if (textLength == 0)
            {
                inputTextBox.Background = Brushes.LightYellow;
            }
            else if (textLength < 10)
            {
                inputTextBox.Background = Brushes.LightGreen;
            }
            else if (textLength < 20)
            {
                inputTextBox.Background = Brushes.LightBlue;
            }
            else
            {
                inputTextBox.Background = Brushes.LightPink;
            }

            if (textLength > 0)
            {
                resultTextBox.Text = $"Готово к обработке ({textLength} символов)";
                resultTextBox.Foreground = Brushes.Green;
            }
            else
            {
                resultTextBox.Text = "Результат появится здесь";
                resultTextBox.Foreground = Brushes.Gray;
            }
        }

        private void inputTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (inputTextBox.Text == "Введите текст здесь")
            {
                inputTextBox.Text = "";
                inputTextBox.Foreground = Brushes.Black;
            }

            inputTextBox.BorderThickness = new Thickness(2);
            inputTextBox.BorderBrush = Brushes.Blue;
        }

        private void inputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(inputTextBox.Text))
            {
                inputTextBox.Text = "Введите текст здесь";
                inputTextBox.Foreground = Brushes.Gray;
            }

            inputTextBox.BorderThickness = new Thickness(1);
            inputTextBox.BorderBrush = Brushes.Gray;
        }

        private void actionButton_MouseEnter(object sender, MouseEventArgs e)
        {
            actionButton.Background = Brushes.DarkOrange;
            actionButton.Foreground = Brushes.White;
            actionButton.Cursor = Cursors.Hand;
            actionButton.FontSize = 15;
        }

        private void actionButton_MouseLeave(object sender, MouseEventArgs e)
        {
            actionButton.Background = Brushes.DodgerBlue;
            actionButton.Foreground = Brushes.White;
            actionButton.Cursor = Cursors.Arrow;
            actionButton.FontSize = 14;
        }
        private void inputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                actionButton_Click(sender, e);
                e.Handled = true;
            }
        }
    }
}