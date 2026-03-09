using System;
using Grupica5.Serialization;

namespace Grupica5.Model
{
    public class ProfesorPredmet : ISerializable
    {
        public Profesor Profesor { get; set; }  // Profesor koji predaje predmet
        public Predmet Predmet { get; set; }    // Predmet koji profesor predaje
        

        // Konstruktor sa parametrima
        public ProfesorPredmet(Profesor profesor, Predmet predmet)
        {
            Profesor = profesor;
            Predmet = predmet;
          
        }

        // Serijalizacija u CSV format
        public string[] ToCSV()
        {
            return new string[]
            {
                Profesor.ID.ToString(),   // ID profesora
                Predmet.SifraPredmeta,    // Šifra predmeta
                
            };
        }

        // Deserijalizacija iz CSV formata
        public void FromCSV(string[] values)
        {
            if (values.Length >= 2)
            {
                Profesor = new Profesor { ID = int.Parse(values[0]) }; // Pretpostavka da ID profesora već postoji
                Predmet = new Predmet { SifraPredmeta = values[1] };  // Pretpostavka da predmet postoji
           
            }
        }

        // Metoda za prikaz podataka o vezi profesora i predmeta
        public override string ToString()
        {
            return $"{Profesor.ToString()} predaje {Predmet.NazivPredmeta} ({Predmet.SifraPredmeta})";
        }
    }
}
