using Grupica5.DAO;
using Grupica5.Model;
using System.Linq;  // Dodaj LINQ za ToList() metodu

namespace Grupica5.Console
{
    public class KatedraConsoleView
    {
        private readonly KatedraDAO _katedraDao;

        public KatedraConsoleView(KatedraDAO katedraDao)
        {
            _katedraDao = katedraDao;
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
            System.Console.WriteLine("1: Prikazi sve katedre");
            System.Console.WriteLine("2: Dodaj katedru");
            System.Console.WriteLine("3: Update katedre");
            System.Console.WriteLine("4: Ukloni katedru");
            System.Console.WriteLine("0: Izadji");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllDepartments();
                    break;
                case "2":
                    AddDepartment();
                    break;
                case "3":
                    UpdateDepartment();
                    break;
                case "4":
                    RemoveDepartment();
                    break;
            }
        }

        private void ShowAllDepartments()
        {
            // Konvertuj ObservableCollection u List
            var departmentsList = _katedraDao.GetAllKatedre().ToList();
            PrintDepartments(departmentsList);
        }

        private void PrintDepartments(List<Katedra> departments)
        {
            System.Console.WriteLine("Katedre: ");
            string header = $"Šifra Katedre {"",6} | Naziv {"",21} | Predsednik {"",15} |";
            System.Console.WriteLine(header);
            foreach (Katedra k in departments)
            {
                System.Console.WriteLine(k);
            }
        }

        private void AddDepartment()
        {
            Katedra department = InputDepartment();
            _katedraDao.AddKatedra(department);
            System.Console.WriteLine("Katedra dodat");
        }

        private Katedra InputDepartment()
        {
            System.Console.WriteLine("Unesite šifru katedre: ");
            string code = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite naziv katedre: ");
            string name = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite ime predsednika katedre: ");
            string headName = System.Console.ReadLine() ?? string.Empty;

            // Create a Profesor object for the head of the department
            Profesor head = new Profesor
            {
                Ime = headName
            };

            return new Katedra(code, name, head);
        }

        private void UpdateDepartment()
        {
            string code = InputCode();
            Katedra department = InputDepartment();
            department.SifraKatedre = code;
            Katedra? updatedDepartment = _katedraDao.UpdateKatedra(department);
            if (updatedDepartment == null)
            {
                System.Console.WriteLine("Katedra nije pronađena");
                return;
            }

            System.Console.WriteLine("Katedra ažurirana");
        }

        private string InputCode()
        {
            System.Console.WriteLine("Unesite šifru katedre: ");
            return System.Console.ReadLine() ?? string.Empty;
        }

        private void RemoveDepartment()
        {
            string code = InputCode();
            Katedra? removedDepartment = _katedraDao.RemoveKatedra(code);
            if (removedDepartment == null)
            {
                System.Console.WriteLine("Katedra nije pronađena");
                return;
            }

            System.Console.WriteLine("Katedra uklonjena");
        }
    }
}
