using Grupica5.Model;
using Grupica5.DAO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;

namespace Grupica5.Controller
{
    public class StudentController
    {
        private readonly StudentDAO _studentDao;

        public StudentController()
        {
            _studentDao = new StudentDAO();
        }

        // Dohvati sve studente
        public ObservableCollection<Student> GetAllStudenti()
        {
            return _studentDao.GetAllStudents();
        }

        // Validacija podataka o studentu
        public List<string> ValidateStudent(Student student)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(student.Ime))
                errors.Add("Ime studenta je obavezno.");

            if (string.IsNullOrWhiteSpace(student.Prezime))
                errors.Add("Prezime studenta je obavezno.");

            if (student.DatumRodjenja >= System.DateTime.Now)
                errors.Add("Datum rođenja mora biti u prošlosti.");

            if (string.IsNullOrWhiteSpace(student.KontaktTelefon) || !System.Text.RegularExpressions.Regex.IsMatch(student.KontaktTelefon, @"^\+?[0-9\s]+$"))
                errors.Add("Kontakt telefon mora biti ispravan (samo brojevi i opcioni znak '+').");

            if (string.IsNullOrWhiteSpace(student.EmailAdresa) || !System.Text.RegularExpressions.Regex.IsMatch(student.EmailAdresa, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Email adresa nije validna.");

            return errors;
        }



        // Dodaj novog studenta
        public string AddStudent(Student student)
        {
            var errors = ValidateStudent(student);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            _studentDao.AddStudent(student); // Dodavanje studenta i upis u studenti.csv i indeksi.csv

            return "Student je uspešno dodat.";
        }



        // Ažuriraj postojećeg studenta
        public string UpdateStudent(Student student)
        {
            var errors = ValidateStudent(student);

            if (errors.Count > 0)
                return string.Join("\n", errors);

            var updatedStudent = _studentDao.UpdateStudent(student);

            return updatedStudent != null
                ? "Student je uspešno izmenjen."
                : "Greška prilikom izmene studenta.";
        }

        // Obriši studenta po ID-u
        public string DeleteStudent(int studentId)
        {
            var student = _studentDao.RemoveStudent(studentId);

            if (student == null)
            {
                return "Greška: Student sa datim ID-jem nije pronađen.";
            }

            return "Student je uspešno obrisan.";
        }


        // Pretraga studenta po ID-u
        public Student? GetStudentById(int studentId)
        {
            return _studentDao.GetAllStudents().FirstOrDefault(s => s.ID == studentId);
        }
    }
}
