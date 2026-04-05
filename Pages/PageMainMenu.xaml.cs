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

namespace Library.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageMainMenu.xaml
    /// </summary>
    public partial class PageMainMenu : Page
    {
        public PageMainMenu()
        {
            InitializeComponent();
        }

        private void BtnBooks_Click(object sender, RoutedEventArgs e)
        {
            AppData.mainFrame.Navigate(new PageBooks());
        }

        private void BtnBookCopies_Click(object sender, RoutedEventArgs e)
        {
            AppData.mainFrame.Navigate(new PageBookCopies());
        }

        private void BtnReaders_Click(object sender, RoutedEventArgs e)
        {
            AppData.mainFrame.Navigate(new PageReaders());
        }

        private void BtnIssues_Click(object sender, RoutedEventArgs e)
        {
            AppData.mainFrame.Navigate(new PageIssues());
        }

        private void BtnReservations_Click(object sender, RoutedEventArgs e)
        {
            AppData.mainFrame.Navigate(new PageReservations());
        }
    }
}
