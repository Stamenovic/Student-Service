using Grupica5.Serialization;
using System;

namespace Grupica5.Model
{
    public class Adresa : ISerializable
    {
   
        public string Ulica { get; set; }
        public int Broj { get; set; }
        public string Grad { get; set; }
        public string Drzava { get; set; }

        // Default constructor
        public Adresa() { }

        // Constructor with parameters
        public Adresa(string ulica, int broj, string grad, string drzava)
        {
            Ulica = ulica;
            Broj = broj;
            Grad = grad;
            Drzava = drzava;
        }

        // ToString method to display the address
        public override string ToString()
        {
            return $"{Ulica}, {Broj}, {Grad}, {Drzava}";
        }

        // Constructor that reads from a CSV string
        public Adresa(string csvString)
        {
            var parts = csvString.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 4)
            {
                throw new FormatException("Adresa nije u ispravnom formatu: 'Ulica, Broj, Grad, Drzava'");
            }

            Ulica = parts[0].Trim();

            if (!int.TryParse(parts[1].Trim(), out int broj))
            {
                throw new FormatException($"Broj adrese '{parts[1]}' nije validan broj.");
            }
            Broj = broj;

            Grad = parts[2].Trim();
            Drzava = parts[3].Trim();
        }

        // Implementing ISerializable interface
        public string[] ToCSV()
        {
            return new string[] { Ulica, Broj.ToString(), Grad, Drzava };
        }

        // Implementing FromCSV from ISerializable interface
        public void FromCSV(string[] csvValues)
        {
            if (csvValues.Length != 4)
            {
                throw new FormatException($"CSV data nije u ispravnom formatu. Očekivano: 4 elemenata. Pronađeno: {csvValues.Length}. Podaci: '{string.Join(", ", csvValues)}'");
            }

            // Pridruživanje vrednosti
            Ulica = csvValues[0].Trim();
            if (!int.TryParse(csvValues[1].Trim(), out int parsedBroj))
            {
                throw new FormatException($"Broj adrese '{csvValues[1]}' nije validan broj.");
            }
            Broj = parsedBroj;
            Grad = csvValues[2].Trim();
            Drzava = csvValues[3].Trim();
        }

        // Preopterećena metoda FromCSV za string liniju
        public void FromCSV(string csvLine)
        {
            // Uklanjamo razmake oko linije i unutar zareza
            var csvValues = csvLine.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(v => v.Trim()).ToArray();

            if (csvValues.Length != 4)
            {
                throw new FormatException($"CSV data nije u ispravnom formatu. Očekivano: 4 elemenata. Pronađeno: {csvValues.Length}. Podaci: '{string.Join(", ", csvValues)}'");
            }

            // Pridruživanje vrednosti
            Ulica = csvValues[0];
            if (!int.TryParse(csvValues[1], out int parsedBroj))
            {
                throw new FormatException($"Broj adrese '{csvValues[1]}' nije validan broj.");
            }
            Broj = parsedBroj;
            Grad = csvValues[2];
            Drzava = csvValues[3];
        }





    }
}
