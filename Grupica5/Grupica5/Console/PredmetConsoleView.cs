using Grupica5.DAO;
using Grupica5.Model;
using System;
using System.Linq; // Dodaj LINQ za korišćenje .ToList() i FirstOrDefault()

namespace Grupica5.Console
{
    public class PredmetConsoleView
    {
        private readonly PredmetDAO _predmetDao;

        public PredmetConsoleView(PredmetDAO predmetDao)
        {
            _predmetDao = predmetDao;
        }

        public void RunMenu()
        {
            while (true)
            {
                ShowMenu();
                string userInput = System.Console.ReadLine() ?? "0";
                if (userInput == "0") break;
                HandleMenuInput(userInput);
            }
        }

        private void ShowMenu()
        {
            System.Console.WriteLine("\nIzaberite: ");
            System.Console.WriteLine("1: Prikazi sve predmete");
            System.Console.WriteLine("2: Dodaj predmet");
            System.Console.WriteLine("3: Update predmet");
            System.Console.WriteLine("4: Ukloni predmet");
            System.Console.WriteLine("0: Izadji");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllSubjects();
                    break;
                case "2":
                    AddSubject();
                    break;
                case "3":
                    UpdateSubject();
                    break;
                case "4":
                    RemoveSubject();
                    break;
                default:
                    System.Console.WriteLine("Nevažeći unos. Pokušajte ponovo.");
                    break;
            }
        }

        private void ShowAllSubjects()
        {
            // Pretvaramo ObservableCollection u List koristeći .ToList()
            var predmetList = _predmetDao.GetAllPredmeti().ToList();
            PrintSubjects(predmetList);
        }

        private void PrintSubjects(List<Predmet> subjects)
        {
            System.Console.WriteLine("\nPredmeti: ");
            string header = $"Sifra {"",6} | Naziv {"",21} | ESPB {"",6} | Semestar {"",9} | Godina {"",5} | Profesor {"",15} |";
            System.Console.WriteLine(header);
            foreach (Predmet p in subjects)
            {
                string profesorImePrezime = p.PredmetniProfesor != null ? $"{p.PredmetniProfesor.Ime} {p.PredmetniProfesor.Prezime}" : "Nepoznato";
                System.Console.WriteLine($"{p.SifraPredmeta,-10} | {p.NazivPredmeta,-25} | {p.ESPBBodovi,-4} | {p.Semestar,-8} | {p.GodinaStudije,-5} | {profesorImePrezime,-15} |");
            }
        }

        private void AddSubject()
        {
            Predmet subject = InputSubject();
            _predmetDao.AddPredmet(subject);
            System.Console.WriteLine("Predmet dodat.");
        }

        private Predmet InputSubject()
        {
            System.Console.WriteLine("\nUnesite naziv predmeta: ");
            string naziv = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ESPB bodove: ");
            int espb = ConsoleViewUtils.SafeInputInt();

            System.Console.WriteLine("Unesite semestar (1 za Zimski, 2 za Letnji): ");
            SemestarTip semestar = (ConsoleViewUtils.SafeInputInt() == 1) ? SemestarTip.Zimski : SemestarTip.Letnji;

            System.Console.WriteLine("Unesite godinu studija: ");
            int godina = ConsoleViewUtils.SafeInputInt();

            return new Predmet
            {
                NazivPredmeta = naziv,
                ESPBBodovi = espb,
                Semestar = semestar,
                GodinaStudije = godina,
                PredmetniProfesor = null // Profesor može biti povezan kasnije
            };
        }

        private void UpdateSubject()
        {
            string sifra = InputSifra();
            // Koristi LINQ metodu FirstOrDefault umesto Find
            Predmet? existingSubject = _predmetDao.GetAllPredmeti().FirstOrDefault(p => p.SifraPredmeta == sifra);
            if (existingSubject == null)
            {
                System.Console.WriteLine("\nPredmet nije pronađen.");
                return;
            }

            System.Console.WriteLine("\nIzmena postojećeg predmeta:");
            Predmet updatedSubject = InputSubject();
            updatedSubject.SifraPredmeta = sifra;

            _predmetDao.UpdatePredmet(updatedSubject);
            System.Console.WriteLine("\nPredmet uspešno izmenjen.");
        }

        private string InputSifra()
        {
            System.Console.WriteLine("\nUnesite sifru predmeta: ");
            return System.Console.ReadLine() ?? string.Empty;
        }

        private void RemoveSubject()
        {
            string sifra = InputSifra();
            // Koristi LINQ metodu FirstOrDefault umesto Find
            Predmet? removedSubject = _predmetDao.RemovePredmet(sifra);
            if (removedSubject == null)
            {
                System.Console.WriteLine("\nPredmet nije pronađen.");
                return;
            }

            System.Console.WriteLine("\nPredmet uspešno uklonjen.");
        }
    }
}
