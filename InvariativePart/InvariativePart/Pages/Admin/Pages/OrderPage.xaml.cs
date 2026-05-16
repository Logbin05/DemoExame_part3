using InvariativePart.Models;
using InvariativePart.Pages.Admin.Windows;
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

namespace InvariativePart.Pages.Admin.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            App.instince.Title = "ООО Обувь | Список закзов";
            Refresh();
        }

        private void Refresh()
        {
            var list = App.db.Order.ToList();
            LVOrder.ItemsSource = list.ToList();
        }

        private void LVOrder_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = LVOrder.SelectedItem as Order;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите заказа.");
                return;
            }
            var window = new OrderEditor(selectedItem) { 
                Owner = Application.Current.MainWindow
            };
            window.ShowDialog();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void BthNew_Click(object sender, RoutedEventArgs e)
        {
            var order = new Order();
            var window = new OrderEditor(order)
            {
                Owner = Application.Current.MainWindow
            };
            window.ShowDialog();
        }

        private void BthRemove_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = LVOrder.SelectedItem as Order;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите заказа.");
                return;
            }

            App.db.Order.Remove(selectedItem);
            App.db.SaveChangesAsync();
            MessageBox.Show("Заказ успешно удален");
            return;
        }
    }
}
