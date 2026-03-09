using Grupica5.DAO;
using Grupica5.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
   using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Grupica5.Model
{
    [Serializable]
    public class Profesor : ISerializable, INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        // Staticka promenljiva za pracenje ID-a
        private static int poslednjiId = 0;

        // Polje ID za jedinstveni identifikator profesora
        public int ID { get; set; }

        private int _id;
        private string? _prezime;
        private string? _ime;
        private DateTime _datumRodjenja;
        private Adresa? _adresaStanovanja;
        private string _kontaktTelefon;
        private string _emailAdresa;
        private string? _brojLicneKarte;
        private string? _zvanje;
        private int _godineStaza;
        private List<Predmet> _predmeti = new List<Predmet>();


        public string? Prezime
        {
            get => _prezime;
            set
            {
                _prezime = value;
                OnPropertyChanged();
            }
        }

        public string? Ime
        {
            get => _ime;
            set
            {
                _ime = value;
                OnPropertyChanged();
            }
        }

        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set
            {
                _datumRodjenja = value;
                OnPropertyChanged();
            }
        }

        public Adresa? AdresaStanovanja
        {
            get => _adresaStanovanja;
            set
            {
                _adresaStanovanja = value;
                OnPropertyChanged();
            }
        }

        public string KontaktTelefon
        {
            get => _kontaktTelefon;
            set
            {
                _kontaktTelefon = value;
                OnPropertyChanged();
            }
        }

        public string EmailAdresa
        {
            get => _emailAdresa;
            set
            {
                _emailAdresa = value;
                OnPropertyChanged();
            }
        }

        public string? BrojLicneKarte
        {
            get => _brojLicneKarte;
            set
            {
                _brojLicneKarte = value;
                OnPropertyChanged();
            }
        }

        public string? Zvanje
        {
            get => _zvanje;
            set
            {
                _zvanje = value;
                OnPropertyChanged();
            }
        }

        public int GodineStaza
        {
            get => _godineStaza;
            set
            {
                _godineStaza = value;
                OnPropertyChanged();
            }
        }

        public List<Predmet> Predmeti
        {
            get => _predmeti;
            set
            {
                _predmeti = value;
                OnPropertyChanged();
            }
        }







        // Konstruktor bez parametara
        public Profesor()
        {
            this.ID = ++poslednjiId;
            AdresaStanovanja = new Adresa("Nepoznata ulica", 0, "Nepoznati grad", "Nepoznata drzava");
        }

        // Konstruktor sa svim parametrima
        public Profesor(string prezime, string ime, DateTime datumRodjenja, Adresa adresaStanovanja,
                        string kontaktTelefon, string emailAdresa, string brojLicneKarte,
                        string zvanje, int godineStaza)
        {
            this.ID = ++poslednjiId;
            Prezime = prezime;
            Ime = ime;
            DatumRodjenja = datumRodjenja;
            AdresaStanovanja = adresaStanovanja ?? new Adresa("Nepoznata ulica", 0, "Nepoznati grad", "Nepoznata drzava");
            KontaktTelefon = kontaktTelefon;
            EmailAdresa = emailAdresa;
            BrojLicneKarte = brojLicneKarte;
            Zvanje = zvanje;
            GodineStaza = godineStaza;
            Predmeti = new List<Predmet>();
        }

        // Dodavanje predmeta
        public void DodajPredmet(Predmet predmet)
        {
            if (!Predmeti.Contains(predmet))
            {
                Predmeti.Add(predmet);
                
            }
        }

        // Serijalizacija u CSV
        public string[] ToCSV()
        {
            string predmetiCSV = string.Join(",", Predmeti.Select(p => p.SifraPredmeta)); // Šifre predmeta, odvojene zarezima

            return new string[]
            {
        ID.ToString(),
        Prezime ?? string.Empty,
        Ime ?? string.Empty,
        DatumRodjenja.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        AdresaStanovanja != null ? AdresaStanovanja.ToString() : string.Empty,
        KontaktTelefon,
        EmailAdresa,
        BrojLicneKarte ?? string.Empty,
        Zvanje ?? string.Empty,
        GodineStaza.ToString(),
        predmetiCSV // Dodavanje šifri predmeta u CSV
            };
        }

        // Deserijalizacija iz CSV
        public void FromCSV(string[] values)
        {
            ID = int.Parse(values[0]);
            Prezime = values[1];
            Ime = values[2];
            DatumRodjenja = DateTime.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            AdresaStanovanja = !string.IsNullOrEmpty(values[4]) ? new Adresa(values[4]) : null; // Pretpostavka: `Adresa` ima konstruktor iz stringa
            KontaktTelefon = values[5];
            EmailAdresa = values[6];
            BrojLicneKarte = values[7];
            Zvanje = values[8];
            GodineStaza = int.Parse(values[9]);

            // Parsiranje predmeta
            if (values.Length > 10 && !string.IsNullOrEmpty(values[10]))
            {
                string[] predmetiSifre = values[10].Split(','); // Razdvajanje šifri predmeta
                Predmeti = new List<Predmet>();

                foreach (string sifra in predmetiSifre)
                {
                    Predmet? predmet = PredmetDAO.GetPredmetBySifra(sifra.Trim());
                    if (predmet != null)
                    {
                        Predmeti.Add(predmet);
                    }
                }
               
            }
        }


        // Override ToString
        public override string ToString()
        {
            return $"{Ime} {Prezime}, ID: {ID}, Zvanje: {Zvanje}, Godine staza: {GodineStaza}, " +
                   $"Kontakt: {KontaktTelefon}, Email: {EmailAdresa}, " +
                   $"Predaje predmete: {string.Join(", ", Predmeti.Select(p => p.NazivPredmeta))}";
        }

    }
}