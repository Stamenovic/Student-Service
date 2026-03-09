using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Grupica5.Serialization;

namespace Grupica5.Model
{
    public class Katedra : ISerializable
    {
        public string SifraKatedre { get; set; }  // Šifra katedre
        public string NazivKatedre { get; set; }  // Naziv katedre
        public Profesor SefKatedre { get; set; }
        public List<KatedraProfesor> Profesori { get; set; } = new List<KatedraProfesor>(); // Lista profesora na katedri kao objekti KatedraProfesor


        public Katedra()
        {
            Profesori = new List<KatedraProfesor>();
        }

        // Konstruktor sa string parametrima
        public Katedra(string sifraKatedre, string nazivKatedre, Profesor sefKatedre)
        {
            SifraKatedre = sifraKatedre;
            NazivKatedre = nazivKatedre;
            SefKatedre = sefKatedre;
            Profesori = new List<KatedraProfesor>();
        }

        // Konstruktor sa listom profesora (obavezno kao objekti tipa Profesor)
        public Katedra(string sifraKatedre, string nazivKatedre, Profesor sefKatedre, List<KatedraProfesor> profesoriNaKatedri)
        {
            SifraKatedre = sifraKatedre;
            NazivKatedre = nazivKatedre;
            SefKatedre = sefKatedre;
            Profesori = profesoriNaKatedri; // Lista KatedraProfesor objekata koja sadrži povezane profesore
        }

        // Serijalizacija u CSV format
        public string[] ToCSV()
        {
            // kolone: SifraKatedre | NazivKatedre | SefKatedreID | ProfesorId;ProfesorId;...
            var profesorIds = string.Join(";", Profesori.Select(p => p.ProfesorId));
            return new[]
            {
                SifraKatedre ?? "",
                NazivKatedre ?? "",
                (SefKatedre?.ID ?? -1).ToString(),     // <<< ID umesto ToString()
                profesorIds
            };
        }

        // Deserijalizacija iz CSV formata
        public void FromCSV(string[] values)
        {
            // očekujemo 4 kolone (zadnja može biti prazna)
            SifraKatedre = values.ElementAtOrDefault(0) ?? "";
            NazivKatedre = values.ElementAtOrDefault(1) ?? "";

            // šef po ID-ju (kasnije povezujemo na pravog profesora)
            if (int.TryParse(values.ElementAtOrDefault(2), out var sefId) && sefId >= 0)
                SefKatedre = new Profesor { ID = sefId };   // linkovace se u View/DAO po ID-ju
            else
                SefKatedre = null;

            var ids = (values.ElementAtOrDefault(3) ?? "")
                      .Split(';', StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => int.TryParse(s, out var id) ? id : -1)
                      .Where(id => id >= 0)
                      .ToList();

            Profesori = ids.Select(id => new KatedraProfesor(SifraKatedre, id)).ToList();
        }


        // Metoda za dodavanje profesora (objekat tipa Profesor)
        public void DodajProfesora(Profesor profesor)
        {
            var veza = new KatedraProfesor(SifraKatedre, profesor.ID);
            Profesori.Add(veza);
        }

        public void UkloniProfesoraSaKatedre(int profesorId)
        {
            Profesori.RemoveAll(p => p.ProfesorId == profesorId);
        }

        public string SefImePrezime
        {
            get
            {
                var p = SefKatedre;
                return p == null ? string.Empty : $"{p.Ime} {p.Prezime}";
            }
        }


        // Metoda za prikaz informacija o katedri
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Katedra: {NazivKatedre} (Šifra: {SifraKatedre})");
            sb.AppendLine($"Šef katedre: {SefKatedre}");
            sb.AppendLine("Profesori na katedri:");

            foreach (var profesor in Profesori)
            {
                sb.AppendLine($"- {profesor.ToString()}");
            }

            return sb.ToString();
        } 
    }
}
