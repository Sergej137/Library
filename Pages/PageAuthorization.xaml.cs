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
    /// Логика взаимодействия для PageAuthorization.xaml
    /// </summary>
    public partial class PageAuthorization : Page
    {
        public PageAuthorization()
        {
            InitializeComponent();
        }

        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppData.currentUser = AppData.libraryEntities.Users.FirstOrDefault(u => u.Login == TBoxLogin.Text && u.Password == PBox.Password);
                if (AppData.currentUser == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Здравствуйте, " + AppData.currentUser.Roles.Name.ToLower(),
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    AppData.mainFrame.Navigate(new PageMainMenu());
                    TBoxLogin.Text = string.Empty;
                    PBox.Password = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            AppData.currentUser = null;
        }

        private void BtnEnterAsGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здравствуйте, вы вошли как гость",
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            AppData.mainFrame.Navigate(new PageMainMenu());
        }
    }
}
