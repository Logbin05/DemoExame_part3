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
using VariableLibrary.Services;

namespace VariablePart.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
            App.instince.Title = "Авторизация";
            AuthCode.Text = LoginService.Instance.GetLogin();
        }

        private void BthAuth_Click(object sender, RoutedEventArgs e)
        {
            var input = TBInputCode.Text;
            var codeCheck = AuthCode.Text;

            if (input == codeCheck)
            {
                NavigationService.Navigate(new HomePage());
            }
            else
            {
                MessageBox.Show("Не вернло введен код. Повторите попытку.");
                AuthCode.Text = LoginService.Instance.GetLogin();
                return;
            }
        }
    }
}
