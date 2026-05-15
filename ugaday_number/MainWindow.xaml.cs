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

namespace ugaday_number
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int secretNumber;

        private int popitkacount;
        public MainWindow()
        {
            InitializeComponent();
            StartNewGame();
        }

        //начать новую игру
        private void StartNewGame()
        {
            Random random = new Random();
            secretNumber = random.Next(1, 101);
            popitkacount = 0;
            poskazka.Text = "   подсказка";
            popitka.Text = "   попытка";
            vvod_number.Text = "";
        }
        
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(vvod_number.Text))
            {
                poskazka.Text = "Введи число";
                return;
            }

            if (!int.TryParse(vvod_number.Text, out int userNumber))
            {
                poskazka.Text = "Это не число!";
                return;
            }

            // проверка диапазона
            if (userNumber < 1 || userNumber > 100)
            {
                poskazka.Text = " от 1 до 100";
                return;
            }

            popitkacount++;
            popitka.Text = popitkacount.ToString();

            if (userNumber == secretNumber)
            {
                poskazka.Text = "вы выйграли!";
                return;
            }
            else if (userNumber < secretNumber)
            {
                poskazka.Text = "больше";
                poskazka.Foreground = Brushes.Red;
            }
            else
            {
                poskazka.Text = "меньше";
                poskazka.Foreground = Brushes.Green;
            }
            vvod_number.Text = "";
            vvod_number.Focus();
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
    }
}
