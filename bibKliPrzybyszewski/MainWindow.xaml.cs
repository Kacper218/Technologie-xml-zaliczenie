using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace bibKliPrzybyszewski;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        this.Title = "BIBLIOTEKA Przybyszewski";
    }

    private void NavView_Loaded(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(AuthorsPage));
    }

    private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
        }
        else
        {
            var tag = args.InvokedItemContainer.Tag.ToString();
            switch (tag)
            {
                case "authors":
                    ContentFrame.Navigate(typeof(AuthorsPage));
                    break;
                case "publishers":
                    ContentFrame.Navigate(typeof(PublishersPage));
                    break;
                case "books":
                    ContentFrame.Navigate(typeof(BooksPage));
                    break;
            }
        }
    }
}