using Grupica5.Model;
using Grupica5.Storage;
using System.Collections.ObjectModel;
using System.Linq;

namespace Grupica5.DAO
{
    public class OceneDAO
    {
        private readonly ObservableCollection<Ocena> _ocene;
        private readonly Storage<Ocena> _storage;

        // Konstruktor za inicijalizaciju Storage-a i učitavanje podataka
        public OceneDAO()
        {
            _storage = new Storage<Ocena>("ocene.csv");
            _ocene = new ObservableCollection<Ocena>(_storage.Load());
            _ocene.CollectionChanged += Ocene_CollectionChanged;
        }

        // Handler koji se poziva kada dođe do promene u kolekciji
        private void Ocene_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
        }

        // Dodaj novu ocenu
        public Ocena AddOcena(Ocena ocena)
        {
            _ocene.Add(ocena);
            _storage.Save(_ocene.ToList());
            return ocena;
        }

        // Ažuriraj postojeću ocenu
        public Ocena? UpdateOcena(Ocena ocena)
        {
            Ocena? oldOcena = _ocene.FirstOrDefault(o => o.StudentID == ocena.StudentID && o.SifraPredmeta == ocena.SifraPredmeta);
            if (oldOcena == null) return null;

            oldOcena.VrednostOcene = ocena.VrednostOcene;

            _storage.Save(_ocene.ToList());
            return oldOcena;
        }

        // Ukloni ocene za datog studenta (na osnovu ID-a studenta)
        public void RemoveOceneByStudent(int studentID)
        {
            var oceneZaUklanjanje = _ocene.Where(o => o.StudentID == studentID).ToList();
            foreach (var ocena in oceneZaUklanjanje)
            {
                _ocene.Remove(ocena);
            }
            _storage.Save(_ocene.ToList());
        }

        // Vratiti sve ocene
        public ObservableCollection<Ocena> GetAllOcene()
        {
            return _ocene;
        }
    }
}
