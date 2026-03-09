using Grupica5.DAO;
using Grupica5.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Grupica5.Console
{
    public class ProfesorConsoleView
    {
        private readonly ProfesorDAO _profesorDao;

        public ProfesorConsoleView(ProfesorDAO profesorDao)
        {
            _profesorDao = profesorDao;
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
            System.Console.WriteLine("\nChoose an option: ");
            System.Console.WriteLine("1: Show All professors");
            System.Console.WriteLine("2: Add professor");
            System.Console.WriteLine("3: Update professor");
            System.Console.WriteLine("4: Remove professor");
            System.Console.WriteLine("0: Close");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllProfessors();
                    break;
                case "2":
                    AddProfessor();
                    break;
                case "3":
                    UpdateProfessor();
                    break;
                case "4":
                    RemoveProfessor();
                    break;
            }
        }

        private void ShowAllProfessors()
        {
            // Pretvoriti ObservableCollection u List<Profesor>
            var professors = _profesorDao.GetAllProfesori().ToList();
            PrintProfessors(professors);
        }

        private void PrintProfessors(List<Profesor> professors)
        {
            System.Console.WriteLine("Professors: ");
            string header = $"ID {"",6} | Name {"",21} | Contact {"",6} |";
            System.Console.WriteLine(header);
            foreach (Profesor p in professors)
            {
                System.Console.WriteLine(p);
            }
        }

        private void AddProfessor()
        {
            Profesor professor = InputProfessor();
            _profesorDao.AddProfesor(professor);
            System.Console.WriteLine("Professor added");
        }

        private Profesor InputProfessor()
        {
            System.Console.WriteLine("Enter professor name: ");
            string name = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter professor surname: ");
            string surname = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter professor email: ");
            string email = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Enter contact number: ");
            string contact = System.Console.ReadLine() ?? string.Empty;

            // Pretpostavljamo da možeš da uneseš datum rodjenja
            System.Console.WriteLine("Enter birthdate (yyyy-MM-dd): ");
            DateTime birthDate = DateTime.Parse(System.Console.ReadLine() ?? "01-01-1990");

            // Dodaj unos za adresu i druge parametre (ako su potrebni)
            Adresa address = new Adresa();  // Ako želiš da unosiš adresu, ovo treba proširiti

            // Ostali parametri
            string idCard = "12345";  // Dummy podatak, treba da se unese
            string departmentName = "Department Name";  // Dummy podatak, treba da se unese
            int id = 1;  // Dummy ID, treba da se generiše ili unese

            return new Profesor(name, surname, birthDate, address, email, contact, idCard, departmentName, id);
        }

        private void UpdateProfessor()
        {
            int id = InputId();
            Profesor professor = InputProfessor();
            professor.ID = id;
            Profesor? updatedProfessor = _profesorDao.UpdateProfesor(professor);
            if (updatedProfessor == null)
            {
                System.Console.WriteLine("Professor not found");
                return;
            }

            System.Console.WriteLine("Professor updated");
        }

        private int InputId()
        {
            System.Console.WriteLine("Enter professor id: ");
            return int.Parse(System.Console.ReadLine() ?? "0");
        }

        private void RemoveProfessor()
        {
            int id = InputId();
            Profesor? removedProfessor = _profesorDao.RemoveProfesor(id);
            if (removedProfessor is null)
            {
                System.Console.WriteLine("Professor not found");
                return;
            }

            System.Console.WriteLine("Professor removed");
        }
    }
}
