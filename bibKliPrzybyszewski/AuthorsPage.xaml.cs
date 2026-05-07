using System.Collections.ObjectModel;
using System.Linq;
using bibModelPrzybyszewski.Model;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace bibKliPrzybyszewski;

public sealed partial class AuthorsPage : Page
{
    public ObservableCollection<AutorzyAutor> AuthorsList { get; set; }

    public AuthorsPage()
    {
        var sortedAuthors = App.dbWinUI.AuthorsLst.OrderBy(a => a.nazwisko).ToList();
        AuthorsList = new ObservableCollection<AutorzyAutor>(sortedAuthors);

        this.InitializeComponent();
    }

    protected override void OnNavigatingFrom(NavigatingCancelEventArgs e)
    {
        App.dbWinUI.SaveAuthors(AuthorsList.ToList());
        base.OnNavigatingFrom(e);
    }

    private void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        int nextId = AuthorsList.Count > 0 ? AuthorsList.Max(a => a.id) + 1 : 1;

        var newAuthor = new AutorzyAutor
        {
            id = nextId,
            nazwisko = "NOWY",
            imiê = "Autor",
            rokUr = 2000
        };

        AuthorsList.Add(newAuthor); 
    }

    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (dataGrid.SelectedItem is AutorzyAutor selected)
        {
            AuthorsList.Remove(selected);
        }
    }
}