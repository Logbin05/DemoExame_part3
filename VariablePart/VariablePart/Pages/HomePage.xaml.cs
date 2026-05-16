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
    /// Логика взаимодействия для HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            App.instince.Title = "Главная страница";
            var genre = DBService.Instance.GetModelData<BookGenre>();
            var author = DBService.Instance.GetModelData<Author>();
            author.Insert(0, new Author { Id = 0, FullName = "Все авторы" });
            genre.Insert(0, new BookGenre { Id = 0, Name = "Все жанры" });
            CBGenre.ItemsSource = genre;
            CBAuthor.ItemsSource = author;

            CBAuthor.SelectedIndex = 0;
            CBGenre.SelectedIndex = 0;
            Refresh();
        }

        private void Refresh()
        {
            var list = DBService.Instance.GetModelData<Book>();
            var search = TBSearch.Text;
            var genre = CBGenre.SelectedItem as BookGenre;
            var author = CBAuthor.SelectedItem as Author;

            if (!string.IsNullOrWhiteSpace(search))
            {
                list = list.Where(x =>
                x.Title.Contains(search) ||
                x.Description.Contains(search)).ToList();
            }

            if (genre != null && genre.Id != 0)
            {
                list = list.Where(x => x.GenreId == genre.Id).ToList();
            }

            if (author != null && author.Id != 0)
            {
                list = list.Where(x => x.AuthorId == author.Id).ToList();
            }

            LVBooks.ItemsSource = list.ToList();

        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void CBAuthor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void CBGenre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();

        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void LVBooks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = LVBooks.SelectedItem as Book;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            NavigationService.Navigate(new MoreInfoPage(selectedItem));
        }
    }
}
