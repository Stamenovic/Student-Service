using Grupica5.Model;
using Grupica5.DAO;
using Grupica5.Observer;
using System;
using System.Collections.Generic;
using System.Linq;  // Za ToList metodu

namespace Grupica5.Controller
{
    public class PredmetiController
    {
        private readonly PredmetDAO _predmetDao;

        public PredmetiController()
        {
            _predmetDao = new PredmetDAO();
        }

        public List<Predmet> GetAllPredmeti()
        {
            // Pretvaramo ObservableCollection u List
            return _predmetDao.GetAllPredmeti().ToList();
        }

        // Metoda za validaciju predmeta
        public List<string> ValidatePredmet(Predmet predmet)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(predmet.NazivPredmeta))
                errors.Add("Naziv predmeta je obavezan.");
            if (string.IsNullOrWhiteSpace(predmet.SifraPredmeta))
                errors.Add("Šifra predmeta je obavezna.");
            if (predmet.ESPBBodovi <= 0)
                errors.Add("ESPB bodovi moraju biti pozitivan broj.");
            if (predmet.GodinaStudije < 1 || predmet.GodinaStudije > 6)
                errors.Add("Godina studija mora biti između 1 i 6.");
            if (predmet.PredmetniProfesor == null)
                errors.Add("Predmet mora imati dodeljenog profesora.");

            return errors;
        }

        // Metoda za dodavanje novog predmeta
        public string AddPredmet(Predmet predmet)
        {
            var errors = ValidatePredmet(predmet);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            _predmetDao.AddPredmet(predmet);
            return "Predmet je uspešno dodat.";
        }

        // Metoda za ažuriranje podataka predmeta
        public string UpdatePredmet(Predmet predmet)
        {
            var errors = ValidatePredmet(predmet);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            var updatedPredmet = _predmetDao.UpdatePredmet(predmet);

            return updatedPredmet != null
                ? "Predmet je uspešno izmenjen."
                : "Greška prilikom izmene predmeta.";
        }

        // Metoda za brisanje predmeta po šifri
        public string DeletePredmet(string sifraPredmeta)
        {
            var predmet = GetPredmetBySifra(sifraPredmeta);
            if (predmet == null)
                return "Predmet sa unetom šifrom ne postoji.";

            _predmetDao.RemovePredmet(sifraPredmeta);
            return "Predmet je uspešno obrisan.";
        }

        // Metoda za pretragu predmeta po šifri
        public Predmet? GetPredmetBySifra(string sifraPredmeta)
        {
            // Pretvaramo ObservableCollection u List
            return _predmetDao.GetAllPredmeti().ToList().Find(p => p.SifraPredmeta == sifraPredmeta);
        }

        // Metoda za prijavu posmatrača
        public void Subscribe(IObserver observer)
        {
            _predmetDao.Subscribe(observer);
        }
    }
}
