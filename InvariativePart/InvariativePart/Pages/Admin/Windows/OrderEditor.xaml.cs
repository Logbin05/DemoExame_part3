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
using System.Windows.Shapes;

namespace InvariativePart.Pages.Admin.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderEditor.xaml
    /// </summary>
    public partial class OrderEditor : Window
    {
        Order context;
        public OrderEditor(Order order)
        {
            InitializeComponent();
            context = order;
            DataContext = context;

            if (context.ID == 0)
            {
                Title = "Создание заказа";
                CBUser.Visibility = Visibility.Visible;
                SelectOwner.Visibility = Visibility.Visible;
            }
            else
            {
                Title = $"Редактирование заказа: {order.NumberOder}";
                CBUser.Visibility = Visibility.Hidden;
                SelectOwner.Visibility = Visibility.Hidden;

            }

            CBStatus.ItemsSource = App.db.OrderStatus.ToList();
            CBAddess.ItemsSource = App.db.DeliveryPoint.ToList();
            CBUser.ItemsSource = App.db.User.ToList();
            ListProduct();
            ItemListUser();
        }

        private void ListProduct()
        {
            var list = App.db.Product.ToList();
            DGProduct.ItemsSource = list.ToList();
        }

        private void ItemListUser()
        {
            var list = App.db.OrderItem.ToList();
            DGItemUser.ItemsSource = list.Where(x => x.OrderID == context.ID).ToList();
        }

        private void BthAdd_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGProduct.SelectedItem as Product;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите предмет.");
                return;
            }

            var item = new OrderItem()
            {
                Product = selectedItem,
                OrderID = context.ID,
                Amount = 1,
            };

            App.db.OrderItem.Add(item);
            App.db.SaveChangesAsync();
            MessageBox.Show("Предмет успешно добавлен в заказ", "Операция", MessageBoxButton.OK);
            ItemListUser();

        }

        private void BthRemoveFrom_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGItemUser.SelectedItem as OrderItem;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите предмет.");
                return;
            }

            App.db.OrderItem.Remove(selectedItem);
            App.db.SaveChangesAsync();
            MessageBox.Show("Предмет удален из заказа", "Операция", MessageBoxButton.OK);
            ItemListUser();


        }

        private void BthSave_Click(object sender, RoutedEventArgs e)
        {
            string errorMessage = "";
            if (context.OrderStatus == null)
                errorMessage += "Статус заказа не может быть пустым";
            if (context.DeliveryPoint == null)
                errorMessage += "Пункт выдачи заказа не может быть пустым";
            if (context.User == null)
                errorMessage += "Владелец заказа не может быть пустым";
            if (context.DateOrder == null)
                errorMessage += "Дата заказа не может быть пустым";
            if (context.DateOrder == null)
                errorMessage += "Дата доставки заказа не может быть пустым";

            if (!string.IsNullOrWhiteSpace(errorMessage))
            {
                MessageBox.Show(errorMessage);
                return;
            }

            try
            {
                if (context.ID == 0)
                {

                    App.db.Order.Add(context);
                    MessageBox.Show("Заказа успешно создан.");
                }
                App.db.SaveChangesAsync();
                MessageBox.Show("Данные сохранены.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                return;
            }
        }

        private void BthCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
