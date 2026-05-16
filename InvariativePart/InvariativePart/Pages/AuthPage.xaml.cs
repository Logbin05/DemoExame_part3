using InvariativePart.Models;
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

namespace InvariativePart.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
            App.instince.Title = "ООО Обувь | Авторизация";
        }

        // Функция авторизации
        private void Auth(User user)
        {
            App.LoggedUser = user;
            var authUser = App.LoggedUser;

            switch (authUser.RoleID)
            {
                case 1:
                    NavigationService.Navigate(new Client.MainPage());
                    break;
                case 2:
                    NavigationService.Navigate(new Admin.MainPage());
                    break;
                case 3:
                    NavigationService.Navigate(new Manager.MainPage());
                    break;

                default:
                    MessageBox.Show("Такого роли не существует", "Предупрждение", MessageBoxButton.OKCancel);
                    break;
            }
        }

        private void BthAuth_Click(object sender, RoutedEventArgs e)
        {
            var login = TBLogin.Text;
            var password = PBPass.Password;

            var user = App.db.User.FirstOrDefault(x => x.Login == login && x.Password == password);

            if (user != null)
            {
                Auth(user);
            } else
            {
                MessageBox.Show("Такого пользователя нету в базе данных.");
                return;
            }

        }

        private void BthGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestPage());
        }
    }
}
