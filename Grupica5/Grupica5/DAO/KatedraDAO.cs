using Grupica5.Model;
using Grupica5.Storage;
using System.Collections.ObjectModel;

namespace Grupica5.DAO
{
    public class KatedraDAO
    {
        private readonly ObservableCollection<Katedra> _katedre;  // Koristimo ObservableCollection
        private readonly Storage<Katedra> _storage;

        // Konstruktor za inicijalizaciju Storage-a i učitavanje podataka
        public KatedraDAO()
        {
            _storage = new Storage<Katedra>("katedre.csv");
            _katedre = new ObservableCollection<Katedra>(_storage.Load());
            _katedre.CollectionChanged += Katedre_CollectionChanged; // Dodajemo event handler za promene u kolekciji
        }

        // Handler koji se poziva kada dođe do promene u kolekciji
        private void Katedre_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Ovaj metod može biti korišćen za obavestiti posmatrače ili osvežiti UI
            // Ako koristite Observer pattern, pozovite NotifyObservers ovde
            // NotifyObservers();
        }

        // Dodaj novu Katedru
        public Katedra AddKatedra(Katedra katedra)
        {
            _katedre.Add(katedra);  // Dodajemo Katedru u ObservableCollection
            _storage.Save(_katedre.ToList()); // Snimanje ažurirane liste u storage
            return katedra;
        }

        // Ažuriraj postojeću Katedru
        public Katedra? UpdateKatedra(Katedra katedra)
        {
            Katedra? oldKatedra = GetKatedraBySifra(katedra.SifraKatedre);
            if (oldKatedra is null) return null; // Ako ne postoji, vraćamo null

            // Ažuriranje polja
            oldKatedra.NazivKatedre = katedra.NazivKatedre;
            oldKatedra.SefKatedre = katedra.SefKatedre;
            oldKatedra.Profesori = katedra.Profesori;

            // Snimanje promena
            _storage.Save(_katedre.ToList());
            return oldKatedra;
        }

        // Ukloni Katedru prema njenoj šifri
        public Katedra? RemoveKatedra(string sifraKatedre)
        {
            Katedra? katedra = GetKatedraBySifra(sifraKatedre);
            if (katedra == null) return null; // Ako ne postoji, vraćamo null

            _katedre.Remove(katedra);  // Uklanjamo Katedru iz ObservableCollection
            _storage.Save(_katedre.ToList()); // Snimanje promena
            return katedra;
        }

        // Pomoćni metod za pronalaženje Katedre prema šifri
        private Katedra? GetKatedraBySifra(string sifraKatedre)
        {
            return _katedre.FirstOrDefault(k => k.SifraKatedre == sifraKatedre);
        }

        // Vratiti sve Katedre
        public ObservableCollection<Katedra> GetAllKatedre()
        {
            return _katedre;
        }

        // Povezivanje profesora sa katedrom
        public bool AddProfesorToKatedra(string sifraKatedre, Profesor profesor)
        {
            var katedra = GetKatedraBySifra(sifraKatedre);
            if (katedra == null)
            {
                return false; // Katedra nije pronađena
            }

            // Create KatedraProfesor to represent the relationship between the professor and the department
            var katedraProfesor = new KatedraProfesor
            {
                ProfesorId = profesor.ID, // Assuming KatedraProfesor holds the ProfesorId
                                          // Possibly other properties if needed
            };

            katedra.Profesori.Add(katedraProfesor); // Add the KatedraProfesor object to the list
            SaveKatedre(); // Save the changes

            return true;
        }

      


        // Snimanje katedri u storage
        private void SaveKatedre()
        {
            _storage.Save(_katedre.ToList());
        }

        public void Save()
        {
            SaveKatedre();  // poziva tvoju postojeću privatnu metodu
        }


    }
}
