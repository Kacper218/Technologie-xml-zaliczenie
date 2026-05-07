using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using bibModelPrzybyszewski;
using bibModelPrzybyszewski.Model;

namespace bibKliPrzybyszewski;

public class BDLibraryWinUI
{
    private BDLibrary _coreDb;
    public List<AutorzyAutor> AuthorsLst { get; set; }
    public List<WydawcyWydawca> PublishersLst { get; set; }

    public List<KsiążkiKsiążka> BooksLst { get; set; }

    public BDLibraryWinUI()
    {
        string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        _coreDb = new BDLibrary(path);
        _coreDb.TestData();
        LoadData();
    }

    public void LoadData()
    {
        var authData = _coreDb.DeserializeData<Autorzy>(_coreDb.authorsFile);
        AuthorsLst = authData?.Autor?.ToList() ?? new List<AutorzyAutor>();

        var pubData = _coreDb.DeserializeData<Wydawcy>(_coreDb.publishersFile);
        PublishersLst = pubData?.Wydawca?.ToList() ?? new List<WydawcyWydawca>();

        var bookData = _coreDb.DeserializeData<Książki>(_coreDb.booksFile);
        BooksLst = bookData?.Książka?.ToList() ?? new List<KsiążkiKsiążka>();
    }

    public void SaveAuthors(List<AutorzyAutor> list)
    {
        var data = new Autorzy { Autor = list.ToArray() };
        _coreDb.SerializeData(_coreDb.authorsFile, data);
    }

    public void SavePublishers(List<WydawcyWydawca> list)
    {
        var data = new Wydawcy { Wydawca = list.ToArray() };
        _coreDb.SerializeData(_coreDb.publishersFile, data);
    }

    public void SaveBooks(List<KsiążkiKsiążka> list)
    {
        var data = new Książki { Książka = list.ToArray() };
        _coreDb.SerializeData(_coreDb.booksFile, data);
    }
}