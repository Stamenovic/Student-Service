using Grupica5.Model;
using Grupica5.Serialization;
using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Text;

public class Indeks : Grupica5.Serialization.ISerializable
{
    // Svojstva
    public string OznakaSmera { get; set; }
    public int BrojUpisa { get; set; }
    public int GodinaUpisa { get; set; }

    // Konstruktor
    public Indeks(int studentID, string oznakaSmera, int brojUpisa, int godinaUpisa)
    {
        OznakaSmera = oznakaSmera;
        BrojUpisa = brojUpisa;
        GodinaUpisa = godinaUpisa;
    }

    public Indeks() { }

    public Indeks(string ceoIndeks)
    {
        var indeksParts = ceoIndeks.Split('/');
        OznakaSmera = new string(indeksParts[0].TakeWhile(char.IsLetter).ToArray());
        BrojUpisa = int.Parse(new string(indeksParts[0].SkipWhile(char.IsLetter).ToArray()));
        GodinaUpisa = int.Parse(indeksParts[1]);
    }

    // Metoda za konverziju u CSV format
    public string[] ToCSV()
    {
        return new string[] { OznakaSmera, BrojUpisa.ToString(), GodinaUpisa.ToString() };
    }

    // Implementacija ISerializable
    public string[] ToCSVArray()
    {
        return new string[] { OznakaSmera, BrojUpisa.ToString(), GodinaUpisa.ToString() };
    }

    public void FromCSV(string[] csvValues)
    {
        if (csvValues.Length != 3)
        {
            throw new FormatException($"CSV data nije u ispravnom formatu. Očekivano: 4 elemenata. Pronađeno: {csvValues.Length}. Podaci: '{string.Join(", ", csvValues)}'");
        }

        OznakaSmera = csvValues[0].Trim();
        BrojUpisa = int.Parse(csvValues[1].Trim());
        GodinaUpisa = int.Parse(csvValues[2].Trim());
    }

    public override string ToString()
    {
        return $"{OznakaSmera} {BrojUpisa}/{GodinaUpisa}";
    }
}
