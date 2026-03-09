using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Grupica5.Model;

namespace GUI.DTO
{
    public class PredmetDTO : INotifyPropertyChanged
    {
        public string SifraPredmeta { get; set; }

        private string nazivPredmeta;
        public string NazivPredmeta
        {
            get { return nazivPredmeta; }
            set
            {
                if (value != nazivPredmeta)
                {
                    nazivPredmeta = value;
                    OnPropertyChanged();
                }
            }
        }

        private int espbBodovi;
        public int ESPBBodovi
        {
            get { return espbBodovi; }
            set
            {
                if (value != espbBodovi)
                {
                    espbBodovi = value;
                    OnPropertyChanged();
                }
            }
        }

        private int godinaStudije;
        public int GodinaStudije
        {
            get { return godinaStudije; }
            set
            {
                if (value != godinaStudije)
                {
                    godinaStudije = value;
                    OnPropertyChanged();
                }
            }
        }

        private string semestar;
        public string Semestar
        {
            get { return semestar; }
            set
            {
                if (value != semestar)
                {
                    semestar = value;
                    OnPropertyChanged();
                }
            }
        }

        private string predmetniProfesor;
        public string PredmetniProfesor
        {
            get { return predmetniProfesor; }
            set
            {
                if (value != predmetniProfesor)
                {
                    predmetniProfesor = value;
                    OnPropertyChanged();
                }
            }
        }

        public Predmet ToPredmet()
        {
            return new Predmet
            {
                SifraPredmeta = SifraPredmeta,
                NazivPredmeta = NazivPredmeta,
                ESPBBodovi = ESPBBodovi,
                GodinaStudije = GodinaStudije,
                Semestar = Enum.Parse<SemestarTip>(Semestar)
            };
        }

        public PredmetDTO() { }

        public PredmetDTO(Predmet predmet)
        {
            SifraPredmeta = predmet.SifraPredmeta;
            NazivPredmeta = predmet.NazivPredmeta;
            ESPBBodovi = predmet.ESPBBodovi;
            GodinaStudije = predmet.GodinaStudije;
            Semestar = predmet.Semestar.ToString();
            PredmetniProfesor = predmet.PredmetniProfesor != null
                ? $"{predmet.PredmetniProfesor.Ime} {predmet.PredmetniProfesor.Prezime}"
                : null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
