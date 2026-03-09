using System;
using System.Collections.Generic;
using System.Linq;
using Grupica5.Serialization;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using Grupica5.DAO;

namespace Grupica5.Model
{
    public enum SemestarTip
    {
        Letnji,
        Zimski
    }


    public class Predmet : ISerializable, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private string _sifraPredmeta;
        public string SifraPredmeta
        {
            get => _sifraPredmeta;
            set
            {
                if (_sifraPredmeta != value)
                {
                    _sifraPredmeta = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _nazivPredmeta;
        public string NazivPredmeta
        {
            get => _nazivPredmeta;
            set
            {
                if (_nazivPredmeta != value)
                {
                    _nazivPredmeta = value;
                    OnPropertyChanged();
                }
            }
        }

        private SemestarTip _semestar;
        public SemestarTip Semestar
        {
            get => _semestar;
            set
            {
                if (_semestar != value)
                {
                    _semestar = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _godinaStudije;
        public int GodinaStudije
        {
            get => _godinaStudije;
            set
            {
                if (_godinaStudije != value)
                {
                    _godinaStudije = value;
                    OnPropertyChanged();
                }
            }
        }

        private Profesor? _predmetniProfesor;
        public Profesor? PredmetniProfesor
        {
            get => _predmetniProfesor;
            set
            {
                if (_predmetniProfesor != value)
                {
                    _predmetniProfesor = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ProfesorImePrezime)); // Obavesti UI za zavisno svojstvo
                }
            }
        }

        private int _espbBodovi;
        public int ESPBBodovi
        {
            get => _espbBodovi;
            set
            {
                if (_espbBodovi != value)
                {
                    _espbBodovi = value;
                    OnPropertyChanged();
                }
            }
        }





        public List<Student> SpisakPolozili { get; set; } = new List<Student>();
        public List<Student> SpisakNisuPolozili { get; set; } = new List<Student>();

        // Konstruktor bez parametara
        public Predmet() { }

        // Konstruktor sa parametrima
        public Predmet(string sifraPredmeta, string nazivPredmeta, SemestarTip semestar,
                       int godinaStudija, Profesor predmetniProfesor, int espbBodovi)
        {
            SifraPredmeta = sifraPredmeta;
            NazivPredmeta = nazivPredmeta;
            Semestar = semestar;
            GodinaStudije = godinaStudija;
            PredmetniProfesor = predmetniProfesor;
            ESPBBodovi = espbBodovi;
        }

        // Implementacija ISerializable
        
            // Serijalizujemo osnovne informacije o predmetu
            public string[] ToCSV()
            {
                return new string[]
                {
                    SifraPredmeta,
                    NazivPredmeta,
                    Semestar.ToString(),
                    GodinaStudije.ToString(),
                    PredmetniProfesor != null ? PredmetniProfesor.ID.ToString() : "-1", // Id profesora
                    ESPBBodovi.ToString()
                };
            }


            public void FromCSV(string[] values)
        {
            if (values.Length >= 6)
            {
                SifraPredmeta = values[0];
                NazivPredmeta = values[1];
                Semestar = Enum.Parse<SemestarTip>(values[2]);
                GodinaStudije = int.Parse(values[3]);
                // Pretpostavka: Profesor će biti kasnije povezan preko šifre
                int profId;
                if (int.TryParse(values[4], out profId) && profId >= 0)
                {
                    var pdao = new ProfesorDAO();
                    PredmetniProfesor = pdao.GetAllProfesori()
                                            .FirstOrDefault(p => p.ID == profId);
                }
                else
                {
                    PredmetniProfesor = null;
                }
                ESPBBodovi = int.Parse(values[5]);
            }
        }

        // Metoda za dodavanje položenih studenata
        public void DodajPolozenogStudenta(Student student)
        {
            if (!SpisakPolozili.Contains(student))
            {
                SpisakPolozili.Add(student);
                SpisakNisuPolozili.Remove(student);
            }
        }

        // Metoda za dodavanje nepoloženih studenata
        public void DodajNepolozenogStudenta(Student student)
        {
            if (!SpisakNisuPolozili.Contains(student) && !SpisakPolozili.Contains(student))
            {
                SpisakNisuPolozili.Add(student);
            }
        }

        // Metoda za prikaz informacija o predmetu
        public override string ToString()
        {
            return $"{NazivPredmeta} ({SifraPredmeta}), Semestar: {Semestar}, Godina: {GodinaStudije}, ESPB: {ESPBBodovi}, Profesor: {ProfesorImePrezime}";
        }

        public string ProfesorImePrezime => PredmetniProfesor != null ? $"{PredmetniProfesor.Ime} {PredmetniProfesor.Prezime}" : "Nepoznato";

        // Studenti koji su kod datog profesora
        public ObservableCollection<Student> UpisaniStudenti { get; set; } = new();

    }
}
