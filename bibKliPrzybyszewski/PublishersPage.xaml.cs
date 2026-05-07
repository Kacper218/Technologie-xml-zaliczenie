using System.Collections.ObjectModel;
using System.Linq;
using bibModelPrzybyszewski.Model;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace bibKliPrzybyszewski;

public sealed partial class PublishersPage : Page
{
    public ObservableCollection<WydawcyWydawca> PublishersList { get; set; }

    public PublishersPage()
    {
        var sortedPubs = App.dbWinUI.PublishersLst.OrderBy(p => p.nazwa).ToList();
        PublishersList = new ObservableCollection<WydawcyWydawca>(sortedPubs);

        this.InitializeComponent();
    }

    protected override void OnNavigatingFrom(NavigatingCancelEventArgs e)
    {
        App.dbWinUI.PublishersLst = PublishersList.ToList();

        App.dbWinUI.SavePublishers(App.dbWinUI.PublishersLst);

        base.OnNavigatingFrom(e);
    }
    private void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        int nextId = PublishersList.Count > 0 ? PublishersList.Max(p => p.id) + 1 : 1;
        PublishersList.Add(new WydawcyWydawca
        {
            id = nextId,
            nazwa = "NOWE WYDAWNICTWO",
            strona = "www.przyklad.pl"
        });
    }

    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (pubGrid.SelectedItem is WydawcyWydawca selected)
        {
            PublishersList.Remove(selected);
        }
    }
}