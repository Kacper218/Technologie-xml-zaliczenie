using System.Xml.Serialization;
using bibModelPrzybyszewski.Model;

namespace bibModelPrzybyszewski;

public class BDLibrary
{
    public string authorsFile;
    public string publishersFile;
    public string booksFile;
    public BDLibrary(string path)
    {
        authorsFile = Path.Combine(path, DefaultFileNames.plikAutorzyPrzybyszewski);
        publishersFile = Path.Combine(path, DefaultFileNames.plikWydawnictwaPrzybyszewski);
        booksFile = Path.Combine(path, DefaultFileNames.plikKsiążkiPrzybyszewski);
    }

    public bool TestData()
    {
        try
        {
            if (!File.Exists(authorsFile))
            {
                var authors = new Autorzy
                {
                    Autor = new AutorzyAutor[] {
                    new AutorzyAutor { id=1, imię="Bolesław", nazwisko="Prus", rokUr=1847 },
                    new AutorzyAutor { id=2, imię="Adam", nazwisko="Mickiewicz", rokUr=1798 },
                    new AutorzyAutor { id=3, imię="Juliusz", nazwisko="Słowacki", rokUr=1809 },
                    new AutorzyAutor { id=4, imię="Henryk", nazwisko="Sienkiewicz", rokUr=1846 },
                    new AutorzyAutor { id=5, imię="Jan", nazwisko="Przybyszewski", rokUr=1990 }
                }
                };
                SerializeData(authorsFile, authors);
            }

            if (!File.Exists(publishersFile))
            {
                var publishers = new Wydawcy
                {
                    Wydawca = new WydawcyWydawca[] {
                    new WydawcyWydawca { id=1, nazwa="Dom Wydawniczy Rebis", strona="www.rebis.com.pl" },
                    new WydawcyWydawca { id=2, nazwa="Wydawnictwo Albatros", strona="www.wydawnictwoalbatros.com" },
                    new WydawcyWydawca { id=3, nazwa="Wydawnictwo Czarne", strona="http://czarne.com.pl" }
                }
                };
                SerializeData(publishersFile, publishers);
            }

            if (!File.Exists(booksFile))
            {
                var books = new Książki
                {
                    Książka = new KsiążkiKsiążka[] {
                            new KsiążkiKsiążka { id=1, tytuł="Lalka", idAutora=1, idWydawnictwa=1, cena=45.0, ISBN="978-83-01" },
                            new KsiążkiKsiążka { id=2, tytuł="Wesele", idAutora=2, idWydawnictwa=4, cena=32.5, ISBN="978-83-02" },
                            new KsiążkiKsiążka { id=3, tytuł="Placówka", idAutora=1, idWydawnictwa=1, cena=28.0, ISBN="978-83-03" },
                            new KsiążkiKsiążka { id=4, tytuł="Inny świat", idAutora=3, idWydawnictwa=3, cena=39.9, ISBN="978-83-04" },
                            new KsiążkiKsiążka { id=5, tytuł="Powrót z gwiazd", idAutora=6, idWydawnictwa=5, cena=42.0, ISBN="978-83-05" },
                            new KsiążkiKsiążka { id=6, tytuł="Heban", idAutora=7, idWydawnictwa=3, cena=35.0, ISBN="978-83-06" },
                            new KsiążkiKsiążka { id=7, tytuł="Faraon", idAutora=1, idWydawnictwa=2, cena=48.0, ISBN="978-83-07" },
                            new KsiążkiKsiążka { id=8, tytuł="Ziemia obiecana", idAutora=8, idWydawnictwa=2, cena=37.0, ISBN="978-83-08" },
                            new KsiążkiKsiążka { id=9, tytuł="Ogniem i mieczem", idAutora=4, idWydawnictwa=4, cena=55.0, ISBN="978-83-09" },
                            new KsiążkiKsiążka { id=10, tytuł="Dzieła zebrane", idAutora=5, idWydawnictwa=1, cena=99.0, ISBN="978-83-10" } 
                        }
                };
                SerializeData(booksFile, books);
            }
            return true;
        }
        catch { return false; }
    }

    public void SerializeData<T>(string fileName, T data)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        using (StreamWriter sw = new StreamWriter(fileName))
        {
            serializer.Serialize(sw, data);
        }
    }

    public T DeserializeData<T>(string fileName)
    {
        if (!File.Exists(fileName)) return default;
        try
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (StreamReader sr = new StreamReader(fileName))
            {
                return (T)serializer.Deserialize(sr);
            }
        }
        catch
        {
            return default;
        }
    }

    public IOrderedEnumerable<AutorzyAutor> ReportAuthorsLQ()
    {
        var data = DeserializeData<Autorzy>(authorsFile);
        return data?.Autor?.OrderBy(a => a.nazwisko);
    }

    public IOrderedEnumerable<WydawcyWydawca> ReportPublishersLQ()
    {
        var data = DeserializeData<Wydawcy>(publishersFile);
        return data?.Wydawca?.OrderBy(p => p.nazwa);
    }

    public List<KsiążkiKsiążkaExt> ReportBooksLQ()
    {
        var bData = DeserializeData<Książki>(booksFile);
        var aData = DeserializeData<Autorzy>(authorsFile);
        var pData = DeserializeData<Wydawcy>(publishersFile);

        if (bData?.Książka == null || aData?.Autor == null || pData?.Wydawca == null)
            return new List<KsiążkiKsiążkaExt>();

        var query = from b in bData.Książka
                    join a in aData.Autor on b.idAutora equals a.id
                    join p in pData.Wydawca on b.idWydawnictwa equals p.id
                    orderby b.tytuł
                    select new KsiążkiKsiążkaExt
                    {
                        id = b.id,
                        tytuł = b.tytuł,
                        idAutora = b.idAutora,
                        idWydawnictwa = b.idWydawnictwa,
                        cena = b.cena,
                        ISBN = b.ISBN,
                        nazwiskoImieAutora = a.nazwisko + " " + a.imię,
                        nazwaWydawnictwa = p.nazwa
                    };

        return query.ToList();
    }
}