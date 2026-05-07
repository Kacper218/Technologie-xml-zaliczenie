using bibModelPrzybyszewski;
using bibModelPrzybyszewski.Model;

string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
BDLibrary db = new BDLibrary(path);
db.TestData();

char choice;
do
{
    Console.Clear();
    Console.WriteLine("MENU ADMINISTRACYJNE - PRZYBYSZEWSKI");
    Console.WriteLine("W - Wyświetl wszystkie dane");
    Console.WriteLine("A - Sprawdź książki autora");
    Console.WriteLine("X - Koniec");
    Console.Write("\nWybierz opcję: ");

    choice = char.ToUpper(Console.ReadKey().KeyChar);
    Console.WriteLine();

    switch (choice)
    {
        case 'W': 
            ShowAllData(db);
            break;
        case 'A':
            Console.Write("Podaj nazwisko autora: ");
            string search = Console.ReadLine();
            ShowBooksByAuthor(db, search);
            break;
    }

    if (choice != 'X')
    {
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
        Console.ReadKey();
    }

} while (choice != 'X');

static void ShowAllData(BDLibrary db)
{
    Console.WriteLine("\n--- LISTA AUTORÓW (LINQ) ---");
    var authors = db.ReportAuthorsLQ();
    if (authors != null)
    {
        foreach (var a in authors)
        {
            Console.WriteLine($"{a.id,-3} {a.nazwisko,-15} {a.imię,-12} ({a.rokUr})");
        }
    }
    else Console.WriteLine("Brak danych o autorach.");

    Console.WriteLine("\n--- LISTA WYDAWCÓW (LINQ) ---");
    var publishers = db.ReportPublishersLQ();
    if (publishers != null)
    {
        foreach (var p in publishers)
        {
            Console.WriteLine($"{p.id,-3} {p.nazwa,-30} {p.strona}");
        }
    }
    else Console.WriteLine("Brak danych o wydawcach.");
}

static void ShowBooksByAuthor(BDLibrary db, string surname)
{
    var books = db.ReportBooksLQ();
    var filtered = books.Where(b => b.nazwiskoImieAutora.Contains(surname, StringComparison.OrdinalIgnoreCase));

    Console.WriteLine($"\n--- KSIĄŻKI AUTORA: {surname} ---");
    foreach (var b in filtered)
    {
        Console.WriteLine($"{b.tytuł,-20} | Autor: {b.nazwiskoImieAutora,-20} | Wydawca: {b.nazwaWydawnictwa}");
    }
}