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

namespace InvariativePart.Pages.Manager
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            App.instince.Title = "ООО Обувь | Панель менеджера";
            FullNameUser.Text = App.LoggedUser.FullName;
            MainFrame.Navigate(new Pages.ProductPage());
        }

        private void BthLogOut_Click(object sender, RoutedEventArgs e)
        {
            App.LoggedUser = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void BthOrder_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.OrderPage());
        }

        private void BthProduct_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.ProductPage());
        }
    }
}
