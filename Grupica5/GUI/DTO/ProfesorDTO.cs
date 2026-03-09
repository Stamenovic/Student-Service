using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Grupica5.Model;

namespace GUI.DTO
{
    public class ProfesorDTO : INotifyPropertyChanged
    {
        public int ID { get; set; }

        private string prezime;
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged();
                }
            }
        }

        private string ime;
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged();
                }
            }
        }

        private string kontaktTelefon;
        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged();
                }
            }
        }

        private string emailAdresa;
        public string EmailAdresa
        {
            get { return emailAdresa; }
            set
            {
                if (value != emailAdresa)
                {
                    emailAdresa = value;
                    OnPropertyChanged();
                }
            }
        }

        private string zvanje;
        public string Zvanje
        {
            get { return zvanje; }
            set
            {
                if (value != zvanje)
                {
                    zvanje = value;
                    OnPropertyChanged();
                }
            }
        }

        private int godineStaza;
        public int GodineStaza
        {
            get { return godineStaza; }
            set
            {
                if (value != godineStaza)
                {
                    godineStaza = value;
                    OnPropertyChanged();
                }
            }
        }

        public Profesor ToProfesor()
        {
            return new Profesor
            {
                ID = ID,
                Prezime = Prezime,
                Ime = Ime,
                KontaktTelefon = KontaktTelefon,
                EmailAdresa = EmailAdresa,
                Zvanje = Zvanje,
                GodineStaza = GodineStaza
            };
        }

        public ProfesorDTO() { }

        public ProfesorDTO(Profesor profesor)
        {
            ID = profesor.ID;
            Prezime = profesor.Prezime;
            Ime = profesor.Ime;
            KontaktTelefon = profesor.KontaktTelefon;
            EmailAdresa = profesor.EmailAdresa;
            Zvanje = profesor.Zvanje;
            GodineStaza = profesor.GodineStaza;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
