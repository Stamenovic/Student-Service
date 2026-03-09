
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Runtime.Serialization;
using System.ComponentModel;
using Grupica5.Serialization;

namespace Grupica5.Model
{
    // kreiranje statusa
    public enum StatusStudenta
    {
        B,       //budzet
        S         //samofinansiranje
    }

    
    public class Student : Grupica5.Serialization.ISerializable
    { 

        // Staticka promenljiva za pracenje ID-a
        private static int poslednjiId = 0;

        // Polje ID za jedinstveni identifikator studenta
        public int ID { get; private set; }


        public string Prezime { get; set; }
        public string Ime { get; set; }
        public Indeks BrojIndeksa { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public Adresa AdresaStanovanja { get; set; }
        public string KontaktTelefon { get; set; }
        private string _emailAdresa;
        public string EmailAdresa { get; set; }
        public StatusStudenta Status { get; set; }
        public double ProsecnaOcena => IzracunajProsek();

        private double IzracunajProsek()
        {
            if (SpisakPolozenihIspita == null || SpisakPolozenihIspita.Count == 0)
                return 0;

            return SpisakPolozenihIspita.Average(p => p.VrednostOcene);
        }

       


        public List<Ocena> SpisakPolozenihIspita { get; set; } = new List<Ocena>();
        public List<Predmet> SpisakNepolozenihIspita { get; set; } = new List<Predmet>();


        public string SpisakPolozenihIspitaString =>
            string.Join(", ", SpisakPolozenihIspita.Select(o => $"{o.PredmetNaziv} - {o.VrednostOcene}"));

        public string SpisakNepolozenihIspitaString =>
            string.Join(", ", SpisakNepolozenihIspita.Select(o => o.NazivPredmeta));


        private int trenutnaGodinaStudija;

        //funkcija koja proverava da li je trenutna godina studija veca od 1(student koji je tek upisao) i manja ili jednaka od maksimalne moguce (godina studija bez obnavljanja)
        public int TrenutnaGodinaStudija
        {
            get => trenutnaGodinaStudija;
            set
            {
                int minGodina = 1;
                int maxGodina = 4; // Maksimalna godina studija je 4

                if (value < minGodina || value > maxGodina)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), $"Trenutna godina studija mora biti između {minGodina} i {maxGodina}.");
                }
                trenutnaGodinaStudija = value;
            }
        }

        private static List<Student> studenti = new List<Student>();
        //funkcija koja dodaje predmete iz novog semestra u spisak nepolozenih predmeta
        public void UpisiSemestar(List<Predmet> sviPredmeti, int trenutnaGodinaStudija)
        {
            // Prolazimo kroz sve predmete
            foreach (var predmet in sviPredmeti)
            {
                // Proveravamo da li predmet odgovara trenutnoj godini studija
                if (predmet.GodinaStudije == trenutnaGodinaStudija)
                {
                    // Proveravamo da li je predmet iz trenutnog semestra
                    if ((predmet.Semestar == SemestarTip.Zimski && trenutniSemestar(DateTime.Now)) ||
                        (predmet.Semestar == SemestarTip.Letnji && !trenutniSemestar(DateTime.Now)))
                    {
                        // Dodajemo predmet samo ako već nije na listi nepoloženih

                        if (!SpisakNepolozenihIspita.Contains(predmet))
                        {
                            SpisakNepolozenihIspita.Add(predmet);

                        }
                    }
                }
            }
        }

        //Konstruktor bez parametara
        public Student()
        {
            this.ID = ++poslednjiId;
            Prezime = string.Empty;
            Ime = string.Empty;
            AdresaStanovanja = new Adresa(); // Podrazumevani konstruktor klase Adresa
            KontaktTelefon = string.Empty; // Inicijalizacija sa praznim stringom
            EmailAdresa = string.Empty;    // Inicijalizacija sa praznim stringom
            BrojIndeksa = new Indeks("RA123/2023");     // Pretpostavljamo da klasa Indeks ima podrazumevani konstruktor


        }

        // Konstruktor sa parametrima
        public Student(Indeks brojIndeksa, string prezime, string ime, DateTime datumRodjenja,
                       Adresa adresaStanovanja, string kontaktTelefon, string emailAdresa,

                       int trenutnaGodinaStudija, StatusStudenta status, List<Predmet> sviPredmeti)
        {
            this.ID = ++poslednjiId;
            BrojIndeksa = brojIndeksa;
            Prezime = prezime;
            Ime = ime;
            DatumRodjenja = datumRodjenja;
            AdresaStanovanja = adresaStanovanja;
            KontaktTelefon = kontaktTelefon;
            EmailAdresa = emailAdresa;
            TrenutnaGodinaStudija = trenutnaGodinaStudija;
            Status = status;



            UpisiSemestar(sviPredmeti, trenutnaGodinaStudija); //dodaje mu predmete koje treba da slusa u toj godini


        }



        private void AzurirajNepolozeneIspite()
        {
            SpisakNepolozenihIspita = SpisakNepolozenihIspita
                .Where(p => !SpisakPolozenihIspita.Any(o => o.PredmetNaziv == p.NazivPredmeta))
                .ToList();

        }

        



        // Metoda za prikaz informacija o studentu
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"ID: {ID}");  // Prikaz ID studenta
            sb.AppendLine($"Broj indeksa: {BrojIndeksa}");          // Pozivamo ToString iz Indeks klase
            sb.AppendLine($"Ime: {Ime} {Prezime}");
            sb.AppendLine($"Datum rođenja: {DatumRodjenja.ToShortDateString()}");
            sb.AppendLine($"Adresa: {AdresaStanovanja}");          // Pozivamo ToString iz Adresa klase
            sb.AppendLine($"Kontakt telefon: {KontaktTelefon}");
            sb.AppendLine($"Email adresa: {EmailAdresa}");
            sb.AppendLine($"Status: {Status}");
            sb.AppendLine($"Prosečna ocena: {ProsecnaOcena}");

            if (SpisakPolozenihIspita.Any())
            {
                sb.AppendLine($"Spisak položenih ispita: {string.Join(", ", SpisakPolozenihIspita.Select(o => o.VrednostOcene))}");
            }
            else
            {
                sb.AppendLine("Spisak položenih ispita: Nema položenih ispita.");
            }

            if (SpisakNepolozenihIspita.Any())
            {
                sb.AppendLine($"Spisak nepoloženih ispita: {string.Join(", ", SpisakNepolozenihIspita.Select(p => p.NazivPredmeta))}");
            }
            else
            {
                sb.AppendLine("Spisak nepoloženih ispita: Nema nepoloženih ispita.");
            }

            return sb.ToString();
        }

        // Metoda za dobijanje tipa statusa
        private string Statusi(StatusStudenta status)
        {
            return status switch
            {
                StatusStudenta.B => "Budžet",
                StatusStudenta.S => "Samofinansiranje",
                _ => "Nepoznat status"
            };
        }

        public bool trenutniSemestar(DateTime datum)
        {
            int mesec = datum.Month;
            // Zimski semestar (oktobar do mart),  Letnji semestar (mart do avgust)
            if (mesec >= 10 || mesec <= 3) // Zimski semestar
                return true;

            return false; // Letnji semestar
        }

        public string[] ToCSV()
        {
            return new string[] {
                ID.ToString(),
                Ime,
                Prezime,
                BrojIndeksa.ToString(),
                DatumRodjenja.ToString("yyyy-MM-dd"),
                AdresaStanovanja.ToString(),
                KontaktTelefon,
                EmailAdresa,
                Status.ToString(),
                TrenutnaGodinaStudija.ToString(), // Dodaj godinu studija
                ProsecnaOcena.ToString()
            };
        }



        public void FromCSV(string[] values)
        {
            ID = int.Parse(values[0]);
            Ime = values[1];
            Prezime = values[2];
            BrojIndeksa = new Indeks(values[3]);
            DatumRodjenja = DateTime.Parse(values[4]);
            AdresaStanovanja = new Adresa(values[5]);
            KontaktTelefon = values[6];
            EmailAdresa = values[7];
            Status = Enum.Parse<StatusStudenta>(values[8]);
            TrenutnaGodinaStudija = int.Parse(values[9]); // Parsiranje godine studija
            
        }






    }


}