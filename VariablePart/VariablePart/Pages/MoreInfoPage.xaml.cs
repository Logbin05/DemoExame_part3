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
using VariableLibrary.Models;
using VariableLibrary.Services;

namespace VariablePart.Pages
{
    /// <summary>
    /// Логика взаимодействия для MoreInfoPage.xaml
    /// </summary>
    public partial class MoreInfoPage : Page
    {
        Book context;
        public MoreInfoPage(Book book)
        {
            InitializeComponent();
            App.instince.Title = $"Информация о книге: {book.Title}";
            context = book;
            DataContext = context;
            Refresh();
        }

        private void BthGoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Refresh()
        {
            var list = DBService.Instance.GetModelData<Book>();
            LVBooks.ItemsSource = list.Where(x => x.GenreId == context.GenreId).ToList();
        }

        private void LVBooks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
