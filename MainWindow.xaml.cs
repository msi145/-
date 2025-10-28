using System;
using System.Windows;

namespace FactorialApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
            {
            string input = InputTextBox.Text;

            if (string.IsNullOrEmpty(input))
            {
                ResultTextBlock.Text = "Ошибка: Введите число!";
                return;
            }

            int number;
            try
            {
                number = int.Parse(input);
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: Некорректный ввод!";
                return;
            }

            if (number < 0)
            {
                ResultTextBlock.Text = "Ошибка: Число должно быть положительным!";
                return;
            }

            try
            {
                long factorial = CalculateFactorial(number);
                ResultTextBlock.Text = $"Факториал: {factorial}";
            }
            catch (OverflowException)
            {
                ResultTextBlock.Text = "Ошибка: Переполнение!";
            }
            

        }

        private long CalculateFactorial(int n)
        {
            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result = checked(result * i);
            }
            return result;
        }
    }
}
