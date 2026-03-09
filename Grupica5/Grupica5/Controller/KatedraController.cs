using Grupica5.Model;
using Grupica5.DAO;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Grupica5.Controller
{
    public class KatedraController
    {
        private readonly KatedraDAO _katedraDao;

        public KatedraController()
        {
            _katedraDao = new KatedraDAO();
        }

        // === CRUD nad katedrama ===

        public string AddKatedra(Katedra k)
        {
            if (k == null || string.IsNullOrWhiteSpace(k.SifraKatedre) || string.IsNullOrWhiteSpace(k.NazivKatedre))
                return "Greška: šifra i naziv katedre su obavezni.";

            // jedinstvenost šifre
            if (_katedraDao.GetAllKatedre().Any(x => string.Equals(x.SifraKatedre, k.SifraKatedre, StringComparison.OrdinalIgnoreCase)))
                return "Greška: katedra sa ovom šifrom već postoji.";

            _katedraDao.AddKatedra(k); // DAO ima AddKatedra(k) i čuva u storage-u
            return "Katedra je uspešno dodata.";
        }

        public string UpdateKatedra(Katedra k)
        {
            if (k == null || string.IsNullOrWhiteSpace(k.SifraKatedre) || string.IsNullOrWhiteSpace(k.NazivKatedre))
                return "Greška: šifra i naziv katedre su obavezni.";

            var updated = _katedraDao.UpdateKatedra(k); // null ako ne postoji
            return updated == null ? "Greška: katedra nije pronađena." : "Katedra je uspešno izmenjena.";
        }

        public string DeleteKatedra(string sifraKatedre)
        {
            if (string.IsNullOrWhiteSpace(sifraKatedre))
                return "Greška: nevalidna šifra.";

            var removed = _katedraDao.RemoveKatedra(sifraKatedre);
            return removed == null ? "Greška: katedra nije pronađena." : "Katedra je uspešno obrisana.";
        }

        public ObservableCollection<Katedra> GetAllKatedre()
        {
            return _katedraDao.GetAllKatedre();
        }

        // === dodavanje profesora i čitanje profesora na katedri ===
        public string AddProfesorToKatedra(string sifraKatedre, Profesor profesor)
        {
            return _katedraDao.AddProfesorToKatedra(sifraKatedre, profesor)
                ? "Profesor je uspešno dodat na katedru."
                : "Katedra sa unetom šifrom nije pronađena.";
        }

        public ObservableCollection<Profesor> GetProfesoriNaKatedri(string sifraKatedre)
        {
            var katedra = _katedraDao.GetAllKatedre().FirstOrDefault(k => k.SifraKatedre == sifraKatedre);
            if (katedra == null) return new ObservableCollection<Profesor>();

            var profesori = katedra.Profesori
                .Select(kp => new Profesor { ID = kp.ProfesorId })
                .ToList();

            return new ObservableCollection<Profesor>(profesori);
        }
    }
}
