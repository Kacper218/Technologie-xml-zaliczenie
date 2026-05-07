using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bibModelPrzybyszewski.Model;

[System.Xml.Serialization.XmlRoot("Wydawcy")]
public class Wydawcy
{
    [System.Xml.Serialization.XmlElement("Wydawca")]
    public WydawcyWydawca[] Wydawca { get; set; }
}

public class WydawcyWydawca
{
    [System.Xml.Serialization.XmlAttribute]
    public int id { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string nazwa { get; set; }
    [System.Xml.Serialization.XmlAttribute]
    public string strona { get; set; }
}