using Grupica5.Model;
using Grupica5.DAO;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using Grupica5.Observer;

namespace Grupica5.Controller
{
    public class ProfesoriController
    {
        private readonly ProfesorDAO _profesorDao;
        private readonly KatedraController _katedraController;

        public ProfesoriController()
        {
            _profesorDao = new ProfesorDAO();
            _katedraController = new KatedraController();
        }

        // Metoda za dohvat svih profesora
        public ObservableCollection<Profesor> GetAllProfesori()
        {
            return _profesorDao.GetAllProfesori();
        }

        // Validacija podataka
        public List<string> ValidateProfesor(Profesor profesor)
        {
            var errors = new List<string>();

            // Slična validacija kao i prethodno
            if (string.IsNullOrWhiteSpace(profesor.Ime))
                errors.Add("Ime profesora je obavezno.");
            if (string.IsNullOrWhiteSpace(profesor.Prezime))
                errors.Add("Prezime profesora je obavezno.");
            if (profesor.DatumRodjenja >= DateTime.Now)
                errors.Add("Datum rođenja mora biti u prošlosti.");
            if (string.IsNullOrWhiteSpace(profesor.KontaktTelefon) || !Regex.IsMatch(profesor.KontaktTelefon, @"^\+?[0-9\s]+$"))
                errors.Add("Kontakt telefon mora biti ispravan (samo brojevi i opcioni znak '+').");
            if (string.IsNullOrWhiteSpace(profesor.EmailAdresa) || !Regex.IsMatch(profesor.EmailAdresa, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Email adresa nije validna.");
            if (string.IsNullOrWhiteSpace(profesor.Zvanje))
                errors.Add("Zvanje je obavezno.");
            if (profesor.GodineStaza < 0)
                errors.Add("Godine staža moraju biti pozitivan broj.");
            if (profesor.AdresaStanovanja == null ||
                string.IsNullOrWhiteSpace(profesor.AdresaStanovanja.Ulica) ||
                profesor.AdresaStanovanja.Broj <= 0 ||
                string.IsNullOrWhiteSpace(profesor.AdresaStanovanja.Grad) ||
                string.IsNullOrWhiteSpace(profesor.AdresaStanovanja.Drzava))
            {
                errors.Add("Adresa mora biti kompletna (ulica, broj, grad, država).");
            }

            return errors;
        }

        // Dodavanje profesora
        public string AddProfesor(Profesor profesor)
        {
            var errors = ValidateProfesor(profesor);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            _profesorDao.AddProfesor(profesor);
            return "Profesor je uspešno dodat.";
        }

        // Ažuriranje profesora
        public string UpdateProfesor(Profesor profesor)
        {
            var errors = ValidateProfesor(profesor);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            _profesorDao.UpdateProfesor(profesor);
            return "Profesor je uspešno izmenjen.";
        }

        // Brisanje profesora
        public string DeleteProfesor(int profesorId)
        {
            var profesor = _profesorDao.RemoveProfesor(profesorId);

            if (profesor == null)
            {
                return "Greška: Profesor sa datim ID-jem nije pronađen.";
            }

            return "Profesor je uspešno obrisan.";
        }

        // Metoda za prijavu posmatrača
        public void Subscribe(IObserver observer)
        {
            _profesorDao.Subscribe(observer);
        }

        // Dodavanje profesora na katedru
        public string AddProfesorToKatedra(string sifraKatedre, Profesor profesor)
        {
            return _katedraController.AddProfesorToKatedra(sifraKatedre, profesor);
        }
    }
}
