using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Grupica5.Model;

namespace GUI.DTO
{
    public class KatedraDTO : INotifyPropertyChanged
    {
        public string SifraKatedre { get; set; }

        private string nazivKatedre;
        public string NazivKatedre
        {
            get { return nazivKatedre; }
            set
            {
                if (value != nazivKatedre)
                {
                    nazivKatedre = value;
                    OnPropertyChanged();
                }
            }
        }

        private string sefKatedre;
        public string SefKatedre
        {
            get { return sefKatedre; }
            set
            {
                if (value != sefKatedre)
                {
                    sefKatedre = value;
                    OnPropertyChanged();
                }
            }
        }

        private List<int> profesoriNaKatedri;
        public List<int> ProfesoriNaKatedri
        {
            get { return profesoriNaKatedri; }
            set
            {
                if (value != profesoriNaKatedri)
                {
                    profesoriNaKatedri = value;
                    OnPropertyChanged();
                }
            }
        }

        // Convert DTO to Model (Katedra)
        public Katedra ToKatedra(Profesor sef, List<KatedraProfesor> profesori)
        {
            return new Katedra
            {
                SifraKatedre = SifraKatedre,
                NazivKatedre = NazivKatedre,
                SefKatedre = sef,  // Assuming 'sef' is the correct Profesor object passed from outside
                Profesori = profesori
            };
        }

        // Default constructor
        public KatedraDTO()
        {
            ProfesoriNaKatedri = new List<int>();
        }

        // Constructor to map Katedra to DTO
        public KatedraDTO(Katedra katedra)
        {
            SifraKatedre = katedra.SifraKatedre;
            NazivKatedre = katedra.NazivKatedre;
            // If SefKatedre is null, return "N/A"; otherwise, return its Ime (name)
            SefKatedre = katedra.SefKatedre?.Ime ?? "N/A";

            ProfesoriNaKatedri = new List<int>(); // List of professor IDs

            if (katedra.Profesori != null)
            {
                foreach (var katedraProfesor in katedra.Profesori)
                {
                    // Add each professor's ID to the list
                    ProfesoriNaKatedri.Add(katedraProfesor.ProfesorId);
                }
            }
        }

        // Implementing INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
