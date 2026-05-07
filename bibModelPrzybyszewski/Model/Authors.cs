using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bibModelPrzybyszewski.Model;

[System.Xml.Serialization.XmlRoot("Autorzy")]
public class Autorzy
{
    [System.Xml.Serialization.XmlElement("Autor")]
    public AutorzyAutor[] Autor { get; set; }
}

public class AutorzyAutor
{
    [System.Xml.Serialization.XmlAttribute]
    public int id { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string nazwisko { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string imię { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public int rokUr { get; set; }
}