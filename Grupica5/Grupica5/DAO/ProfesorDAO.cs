using Grupica5.Model;
using Grupica5.Storage;
using Grupica5.Observer;
using System.Collections.ObjectModel;

namespace Grupica5.DAO
{
    public class ProfesorDAO : Subject
    {
        private readonly ObservableCollection<Profesor> _profesori;
        private readonly Storage<Profesor> _storage;

        public ProfesorDAO()
        {
            _storage = new Storage<Profesor>("profesori.csv");
            _profesori = new ObservableCollection<Profesor>(_storage.Load());
            _profesori.CollectionChanged += Profesori_CollectionChanged;
        }

        private void Profesori_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            NotifyObservers();
        }

        private int GenerateId()
        {
            if (_profesori.Count == 0) return 0;
            return _profesori[^1].ID + 1;
        }

        public Profesor AddProfesor(Profesor profesor)
        {
            profesor.ID = GenerateId();
            _profesori.Add(profesor);
            Save();
            return profesor;
        }

        public Profesor? UpdateProfesor(Profesor profesor)
        {
            Profesor? oldProfesor = GetProfesorById(profesor.ID);
            if (oldProfesor is null) return null;

            oldProfesor.Prezime = profesor.Prezime;
            oldProfesor.Ime = profesor.Ime;
            oldProfesor.DatumRodjenja = profesor.DatumRodjenja;
            oldProfesor.AdresaStanovanja = profesor.AdresaStanovanja;
            oldProfesor.KontaktTelefon = profesor.KontaktTelefon;
            oldProfesor.EmailAdresa = profesor.EmailAdresa;
            oldProfesor.BrojLicneKarte = profesor.BrojLicneKarte;
            oldProfesor.Zvanje = profesor.Zvanje;
            oldProfesor.GodineStaza = profesor.GodineStaza;

            Save();
            return oldProfesor;
        }

        public Profesor? RemoveProfesor(int id)
        {
            Profesor? profesor = GetProfesorById(id);
            if (profesor == null) return null;

            _profesori.Remove(profesor);
            Save();
            return profesor;
        }

        public Profesor? GetProfesorById(int id)
        {
            return _profesori.FirstOrDefault(p => p.ID == id);
        }

        public ObservableCollection<Profesor> GetAllProfesori()
        {
            return _profesori;
        }

        public void Save()
        {
            _storage.Save(_profesori.ToList());
        }
    }
}
