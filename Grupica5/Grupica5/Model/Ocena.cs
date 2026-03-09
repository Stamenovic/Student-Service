using Grupica5.Serialization;
using System;

namespace Grupica5.Model
{
    public class Ocena : ISerializable
    {
        public int StudentID { get; set; }
        public string SifraPredmeta { get; set; }

        public string StudentImePrezimeIndeks { get; set; }
        public string PredmetNaziv { get; set; }
        public int VrednostOcene { get; set; }
        public DateTime DatumPolaganja { get; set; }

        // Default constructor
        public Ocena() { }

        // Constructor with parameters for direct creation of an Ocena object
        public Ocena(string studentImePrezimeIndeks, string predmetNaziv, int vrednostOcene, DateTime datumPolaganja)
        {
            if (vrednostOcene < 6 || vrednostOcene > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(vrednostOcene), "Ocena mora biti između 6 i 10.");
            }

            StudentImePrezimeIndeks = studentImePrezimeIndeks;
            PredmetNaziv = predmetNaziv;
            VrednostOcene = vrednostOcene;
            DatumPolaganja = datumPolaganja;
        }

        // Override ToString method for better readability
        public override string ToString()
        {
            return $"{StudentImePrezimeIndeks}, {PredmetNaziv}, {VrednostOcene}, {DatumPolaganja:yyyy-MM-dd}";
        }

        // Implementacija ISerializable interfejsa - konvertovanje u CSV format
        public string[] ToCSV()
        {
            return new string[]
            {
                StudentID.ToString(),
                SifraPredmeta,
                VrednostOcene.ToString(),
                DatumPolaganja.ToString("yyyy-MM-dd")
            };
        }

        public void FromCSV(string[] csvValues)
        {
            if (csvValues.Length != 4)
            {
                throw new FormatException($"CSV data nije u ispravnom formatu. Očekivano: 4 elemenata. Pronađeno: {csvValues.Length}. Podaci: '{string.Join(", ", csvValues)}'");
            }

            StudentID = int.Parse(csvValues[0]);
            SifraPredmeta = csvValues[1];
            VrednostOcene = int.Parse(csvValues[2]);
            DatumPolaganja = DateTime.Parse(csvValues[3]);
        }

        public static Ocena FromCSV(string linija)
        {
            var delovi = linija.Split('|');
            return new Ocena
            {
                StudentID = int.Parse(delovi[0]),
                SifraPredmeta = delovi[1],
                VrednostOcene = int.Parse(delovi[2]),
                DatumPolaganja = DateTime.Parse(delovi[3])
            };
        }
    }
}
