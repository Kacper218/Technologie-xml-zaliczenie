namespace bibModelPrzybyszewski.Model;

[System.Xml.Serialization.XmlRoot("Książki")]
public class Książki
{
    [System.Xml.Serialization.XmlElement("Książka")]
    public KsiążkiKsiążka[] Książka { get; set; }
}

public class KsiążkiKsiążka
{
    [System.Xml.Serialization.XmlAttribute]
    public int id { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string tytuł { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public int idAutora { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public int idWydawnictwa { get; set; } 
    [System.Xml.Serialization.XmlAttribute]
    public double cena { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string ISBN { get; set; }
}

public class KsiążkiKsiążkaExt : KsiążkiKsiążka
{
    public string nazwiskoImieAutora { get; set; }
    public string nazwaWydawnictwa { get; set; }
}