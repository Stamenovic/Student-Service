using Grupica5.DAO;
using Grupica5.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Grupica5.Console
{
    public class StudentConsoleView
    {
        private readonly StudentDAO _studentDao;

        public StudentConsoleView(StudentDAO studentDao)
        {
            _studentDao = studentDao;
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
            System.Console.WriteLine("\nIzaberite opciju: ");
            System.Console.WriteLine("1: Prikaz svih studenata");
            System.Console.WriteLine("2: Dodavanje novog studenta");
            System.Console.WriteLine("3: Izmena podataka o studentu");
            System.Console.WriteLine("4: Brisanje studenta");
            System.Console.WriteLine("0: Izlaz");
        }

        private void HandleMenuInput(string input)
        {
            switch (input)
            {
                case "1":
                    ShowAllStudents();
                    break;
                case "2":
                    AddStudent();
                    break;
                case "3":
                    UpdateStudent();
                    break;
                case "4":
                    RemoveStudent();
                    break;
                default:
                    System.Console.WriteLine("Nevažeći unos. Pokušajte ponovo.");
                    break;
            }
        }

        private void ShowAllStudents()
        {
            var students = _studentDao.GetAllStudents().ToList();
            PrintStudents(students);
        }

        private void PrintStudents(List<Student> students)
        {
            System.Console.WriteLine("\nStudenti: ");
            string header = $"ID {"",6} | Ime {"",10} | Prezime {"",10} | Broj indeksa {"",8} | Email {"",20} |";
            System.Console.WriteLine(header);
            System.Console.WriteLine(new string('-', header.Length));
            foreach (Student s in students)
            {
                System.Console.WriteLine($"{s.ID,-6} | {s.Ime,-10} | {s.Prezime,-10} | {s.BrojIndeksa,-8} | {s.EmailAdresa,-20} |");
            }
        }

        private void AddStudent()
        {
            System.Console.WriteLine("Unesite ime: ");
            string ime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite prezime: ");
            string prezime = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite broj indeksa: ");
            string brojIndeksa = System.Console.ReadLine() ?? string.Empty;

            System.Console.WriteLine("Unesite email adresu: ");
            string email = System.Console.ReadLine() ?? string.Empty;

            Student student = new Student
            {
                Ime = ime,
                Prezime = prezime,
                BrojIndeksa = new Indeks(brojIndeksa),
                EmailAdresa = email
            };

            _studentDao.AddStudent(student);
            System.Console.WriteLine("Student je uspešno dodat.");
        }

        private void UpdateStudent()
        {
            System.Console.WriteLine("Unesite ID studenta za izmenu: ");
            int id = ConsoleViewUtils.SafeInputInt();
            Student? student = _studentDao.GetAllStudents().FirstOrDefault(s => s.ID == id);
            if (student == null)
            {
                System.Console.WriteLine("Student nije pronađen.");
                return;
            }

            System.Console.WriteLine("Unesite novo ime (ostavite prazno za bez izmene): ");
            string novoIme = System.Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(novoIme))
                student.Ime = novoIme;

            System.Console.WriteLine("Unesite novo prezime (ostavite prazno za bez izmene): ");
            string novoPrezime = System.Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(novoPrezime))
                student.Prezime = novoPrezime;

            System.Console.WriteLine("Unesite novi email (ostavite prazno za bez izmene): ");
            string noviEmail = System.Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(noviEmail))
                student.EmailAdresa = noviEmail;

            _studentDao.UpdateStudent(student);
            System.Console.WriteLine("Podaci o studentu su ažurirani.");
        }

        private void RemoveStudent()
        {
            System.Console.WriteLine("Unesite ID studenta za brisanje: ");
            int id = ConsoleViewUtils.SafeInputInt();
            var student = _studentDao.RemoveStudent(id);
            if (student == null)
            {
                System.Console.WriteLine("Student nije pronađen.");
                return;
            }

            System.Console.WriteLine("Student je uspešno obrisan.");
        }
    }
}