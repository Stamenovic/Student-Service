using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Grupica5.Model;

namespace GUI.DTO
{
    public class StudentDTO : INotifyPropertyChanged
    {
        public int ID { get; }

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

        private string brojIndeksa;
        public string BrojIndeksa
        {
            get { return brojIndeksa; }
            set
            {
                if (value != brojIndeksa)
                {
                    brojIndeksa = value;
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

        private double prosecnaOcena;
        public double ProsecnaOcena
        {
            get { return prosecnaOcena; }
            set
            {
                if (value != prosecnaOcena)
                {
                    prosecnaOcena = value;
                    OnPropertyChanged();
                }
            }
        }

        private string statusStudenta;
        public string StatusStudenta
        {
            get { return statusStudenta; }
            set
            {
                if (value != statusStudenta)
                {
                    statusStudenta = value;
                    OnPropertyChanged();
                }
            }
        }

        public StudentDTO(Student student)
        {
            ID = student.ID; // Postavlja ID samo iz originalnog modela
            Ime = student.Ime;
            Prezime = student.Prezime;
            BrojIndeksa = student.BrojIndeksa.ToString();
            EmailAdresa = student.EmailAdresa;
            ProsecnaOcena = student.ProsecnaOcena;
            StatusStudenta = student.Status.ToString();
        }

        public Student ToStudent()
        {
            return new Student
            {
                Ime = this.Ime,
                Prezime = this.Prezime,
                BrojIndeksa = new Indeks(this.BrojIndeksa),
                EmailAdresa = this.EmailAdresa,
                Status = Enum.Parse<StatusStudenta>(this.StatusStudenta)
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
