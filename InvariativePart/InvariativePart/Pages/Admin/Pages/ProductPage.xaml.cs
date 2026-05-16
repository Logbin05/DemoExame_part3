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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            App.instince.Title = "ООО Обувь | Список продуктов";
            var supplier = App.db.Supplier.ToList();
            var sort = CBSorted.Items;
            supplier.Insert(0, new Supplier { ID = 0, Name = "Все поставщики" });
            sort.Add("По умолчанию");
            sort.Add("По возростанию");
            sort.Add("По убыванию");
            CBSupplier.ItemsSource = supplier;
            CBSupplier.SelectedIndex = 0;
            CBSorted.SelectedIndex = 0;
            Refresh();
        }

        private void Refresh()
        {
            var list = App.db.Product.ToList();
            var search = TBSearch.Text;
            var supplier = CBSupplier.SelectedItem as Supplier;
            var sort = CBSorted.SelectedIndex;

            if (!string.IsNullOrWhiteSpace(search))
            {
                list = list.Where(x =>
                    x.Article.Contains(search) ||
                    x.Name.Contains(search) ||
                    x.Description.Contains(search)
                ).ToList();
            }

            if (supplier != null && supplier.ID != 0)
            {
                list = list.Where(x => x.SupplierID == supplier.ID).ToList();
            }

            switch (sort)
            {
                case 0:
                    list = list.ToList();
                    break;
                case 1:
                    list = list.OrderBy(x => x.Amount).ToList();
                    break;
                case 2:
                    list = list.OrderByDescending(x => x.Amount).ToList();
                    break;
                default:
                    list = list.ToList();
                    break;
            }

            LVProduct.ItemsSource = list.ToList();
        }

        private void BthNew_Click(object sender, RoutedEventArgs e)
        {
            var product = new Product();
            var window = new ProductEditor(product)
            {
                Owner = Application.Current.MainWindow
            };
            window.ShowDialog();
        }

        private void BthRemove_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = LVProduct.SelectedItem as Product;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите продукт.");
                return;
            }
            App.db.Product.Remove(selectedItem);
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void CBSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void CBSorted_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }
    }
}
