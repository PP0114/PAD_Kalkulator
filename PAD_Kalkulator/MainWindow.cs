using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace PAD_Kalkulator
{
    public static class Program
    {
        [STAThread] 
        public static void Main()
        {
            Application app = new Application();
            app.Run(new MainWindow());
        }
    }

    public class MainWindow : Window
    {
        private TextBox txtDisplay;
        private double lastNumber;
        private string selectedOperator;

        public MainWindow()
        {
            this.Title = "Prosty Kalkulator";
            this.Height = 350;
            this.Width = 280;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2C3E50"));

            Grid mainGrid = new Grid { Margin = new Thickness(15) };
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            txtDisplay = new TextBox
            {
                FontSize = 28,
                TextAlignment = TextAlignment.Right,
                Margin = new Thickness(0, 0, 0, 15),
                IsReadOnly = true,
                Text = "0",
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1")),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDC3C7")),
                BorderThickness = new Thickness(2),
                Padding = new Thickness(5)
            };
            Grid.SetRow(txtDisplay, 0);
            mainGrid.Children.Add(txtDisplay);

            UniformGrid buttonGrid = new UniformGrid { Columns = 4, Rows = 4 };
            Grid.SetRow(buttonGrid, 1);

            string[] buttons = { "7", "8", "9", "/", "4", "5", "6", "*", "1", "2", "3", "-", "C", "0", "=", "+" };

            foreach (string b in buttons)
            {
                Button btn = new Button
                {
                    Content = b,
                    Margin = new Thickness(3),
                    FontSize = 20,
                    FontWeight = FontWeights.Bold
                };

                if (b == "C")
                {
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C"));
                    btn.Foreground = Brushes.White;
                    btn.Click += BtnClear_Click;
                }
                else if (b == "=")
                {
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ECC71"));
                    btn.Foreground = Brushes.White;
                    btn.Click += BtnEquals_Click;
                }
                else if (b == "/" || b == "*" || b == "-" || b == "+")
                {
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F1C40F"));
                    btn.Click += BtnOperation_Click;
                }
                else
                {
                    btn.Background = Brushes.White;
                    btn.Click += BtnNumber_Click;
                }

                buttonGrid.Children.Add(btn);
            }

            mainGrid.Children.Add(buttonGrid);
            this.Content = mainGrid;
        }

        private void BtnNumber_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string buttonValue = btn.Content.ToString();

            if (txtDisplay.Text == "0")
                txtDisplay.Text = buttonValue;
            else
                txtDisplay.Text += buttonValue;
        }

        private void BtnOperation_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            lastNumber = double.Parse(txtDisplay.Text);
            selectedOperator = btn.Content.ToString();
            txtDisplay.Text = "0";
            txtDisplay.Background = new SolidColorBrush(Colors.LightYellow);
        }

        private void BtnEquals_Click(object sender, RoutedEventArgs e)
        {
            double newNumber;
            if (double.TryParse(txtDisplay.Text, out newNumber))
            {
                double result = 0;
                switch (selectedOperator)
                {
                    case "+": result = lastNumber + newNumber; break;
                    case "-": result = lastNumber - newNumber; break;
                    case "*": result = lastNumber * newNumber; break;
                    case "/":
                        if (newNumber == 0)
                        {
                            MessageBox.Show("Nie dziel przez zero!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        result = lastNumber / newNumber;
                        break;
                }
                txtDisplay.Text = result.ToString();
                txtDisplay.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
                selectedOperator = null;
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
            lastNumber = 0;
            selectedOperator = null;
            txtDisplay.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
        }
    }
}