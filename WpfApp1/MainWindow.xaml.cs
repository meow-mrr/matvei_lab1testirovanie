using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SideATextBox.TextChanged += ValidateInput;
            SideBTextBox.TextChanged += ValidateInput;
            SideCTextBox.TextChanged += ValidateInput;
        }

        private void DetermineButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";
            ResultTextBlock.Text = "";

            if (string.IsNullOrWhiteSpace(SideATextBox.Text) ||
                string.IsNullOrWhiteSpace(SideBTextBox.Text) ||
                string.IsNullOrWhiteSpace(SideCTextBox.Text))
            {
                ErrorTextBlock.Text = "Пожалуйста, введите все три стороны треугольника.";
                return;
            }

            if (!double.TryParse(SideATextBox.Text, out double a) ||
                !double.TryParse(SideBTextBox.Text, out double b) ||
                !double.TryParse(SideCTextBox.Text, out double c))
            {
                ErrorTextBlock.Text = "Пожалуйста, введите корректные числовые значения.";
                return;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                ErrorTextBlock.Text = "Длины сторон должны быть положительными числами.";
                return;
            }

            if (!IsValidTriangle(a, b, c))
            {
                ErrorTextBlock.Text = "Треугольник с такими сторонами не существует.\n" +
                                    "Сумма любых двух сторон должна быть больше третьей стороны.";
                return;
            }

            string triangleType = DetermineTriangleType(a, b, c);
            ResultTextBlock.Text = $"Тип треугольника: {triangleType}";
        }

        private bool IsValidTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }

        private string DetermineTriangleType(double a, double b, double c)
        {
            if (Math.Abs(a - b) < 0.0001 && Math.Abs(b - c) < 0.0001)
            {
                return "Равносторонний";
            }

            if (Math.Abs(a - b) < 0.0001 || Math.Abs(a - c) < 0.0001 || Math.Abs(b - c) < 0.0001)
            {
                return "Равнобедренный";
            }

            return "Разносторонний";
        }

        private void ValidateInput(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
            {
                if (!double.TryParse(textBox.Text, out double result) || result <= 0)
                {
                    textBox.Background = System.Windows.Media.Brushes.LightPink;
                }
                else
                {
                    textBox.Background = System.Windows.Media.Brushes.White;
                }
            }
            else
            {
                textBox.Background = System.Windows.Media.Brushes.White;
            }
        }
    }
}
