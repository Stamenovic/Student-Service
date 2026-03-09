using Grupica5.Model;
using Grupica5.Observer;
using Grupica5.Storage;
using System.Collections.ObjectModel;

namespace Grupica5.DAO
{
    public class PredmetDAO : Subject
    {
        private static ObservableCollection<Predmet> _predmeti;  // Statičko polje
        private readonly Storage<Predmet> _storage;

        public PredmetDAO()
        {
            _storage = new Storage<Predmet>("predmeti.csv");
            if (_predmeti == null)
            {
                _predmeti = new ObservableCollection<Predmet>(_storage.Load());
            }
            _predmeti.CollectionChanged += Predmeti_CollectionChanged;
        }

        private void Predmeti_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            NotifyObservers();
        }

        private string GenerateSifraPredmeta()
        {
            return $"P{_predmeti.Count + 1}";
        }

        public Predmet AddPredmet(Predmet predmet)
        {
            predmet.SifraPredmeta = GenerateSifraPredmeta();
            _predmeti.Add(predmet);
            Save();
            return predmet;
        }

        public Predmet? UpdatePredmet(Predmet predmet)
        {
            Predmet? oldPredmet = GetPredmetBySifra(predmet.SifraPredmeta);
            if (oldPredmet is null) return null;

            oldPredmet.NazivPredmeta = predmet.NazivPredmeta;
            oldPredmet.Semestar = predmet.Semestar;
            oldPredmet.GodinaStudije = predmet.GodinaStudije;
            oldPredmet.PredmetniProfesor = predmet.PredmetniProfesor;
            oldPredmet.ESPBBodovi = predmet.ESPBBodovi;

            Save();
            return oldPredmet;
        }

        public Predmet? RemovePredmet(string sifraPredmeta)
        {
            Predmet? predmet = GetPredmetBySifra(sifraPredmeta);
            if (predmet == null) return null;

            _predmeti.Remove(predmet);
            Save();
            return predmet;
        }

        // Statička metoda pristupa statičkom polju
        public static Predmet? GetPredmetBySifra(string sifraPredmeta)
        {
            return _predmeti.FirstOrDefault(p => p.SifraPredmeta == sifraPredmeta);
        }

        public ObservableCollection<Predmet> GetAllPredmeti()
        {
            return _predmeti;
        }

        public void Save()
        {
            _storage.Save(_predmeti.ToList());
        }
    }
}
