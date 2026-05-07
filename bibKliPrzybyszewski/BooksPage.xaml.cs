using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using bibModelPrzybyszewski.Model;

namespace bibKliPrzybyszewski;

public sealed partial class BooksPage : Page
{    public ObservableCollection<Ksi¹¿kiKsi¹¿kaExt> BooksViewList { get; set; }

    public BooksPage()
    {
        LoadViewData();
        this.InitializeComponent();
    }

    private void LoadViewData()
    {
        var books = App.dbWinUI.BooksLst;
        var authors = App.dbWinUI.AuthorsLst;
        var publishers = App.dbWinUI.PublishersLst;

        if (books == null || authors == null || publishers == null) return;

        var query = from b in books
                    join a in authors on b.idAutora equals a.id into authGroup
                    from a in authGroup.DefaultIfEmpty()
                    join p in publishers on b.idWydawnictwa equals p.id into pubGroup
                    from p in pubGroup.DefaultIfEmpty()
                    select new Ksi¹¿kiKsi¹¿kaExt
                    {
                        id = b.id,
                        tytu³ = b.tytu³,
                        idAutora = b.idAutora,
                        idWydawnictwa = b.idWydawnictwa,
                        cena = b.cena,
                        ISBN = b.ISBN,
                        nazwiskoImieAutora = a != null ? a.nazwisko + " " + a.imiê : "B£¥D ID",
                        nazwaWydawnictwa = p != null ? p.nazwa : "B£¥D ID"
                    };

        BooksViewList = new ObservableCollection<Ksi¹¿kiKsi¹¿kaExt>(query.OrderBy(x => x.tytu³));
    }

    protected override void OnNavigatingFrom(NavigatingCancelEventArgs e)
    {
        if (BooksViewList != null)
        {
            App.dbWinUI.BooksLst = BooksViewList.Select(b => new Ksi¹¿kiKsi¹¿ka
            {
                id = b.id,
                tytu³ = b.tytu³,
                idAutora = b.idAutora,
                idWydawnictwa = b.idWydawnictwa,
                cena = b.cena,
                ISBN = b.ISBN
            }).ToList();

            App.dbWinUI.SaveBooks(App.dbWinUI.BooksLst);
        }
        base.OnNavigatingFrom(e);
    }

    private void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        int nextId = BooksViewList.Count > 0 ? BooksViewList.Max(b => b.id) + 1 : 1;

        BooksViewList.Add(new Ksi¹¿kiKsi¹¿kaExt
        {
            id = nextId,
            tytu³ = "NOWY TYTU£",
            idAutora = 1,
            idWydawnictwa = 1,
            nazwiskoImieAutora = "Wpisz ID autora",
            nazwaWydawnictwa = "Wpisz ID wydawcy"
        });
    }

    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (booksGrid.SelectedItem is Ksi¹¿kiKsi¹¿kaExt selected)
        {
            BooksViewList.Remove(selected);
        }
    }
}