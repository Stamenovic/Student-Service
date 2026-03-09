using Grupica5.Model;
using Grupica5.Storage;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.IO;
using Grupica5.DAO;


namespace Grupica5.DAO
{
    public class StudentDAO
    {
        private readonly ObservableCollection<Student> _studenti; // Koristimo ObservableCollection za automatsko osvežavanje UI-a
        private readonly Storage<Student> _storage; // Skladište za rad sa CSV fajlom
        private readonly IndeksDAO _indeksDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly OceneDAO _oceneDAO;



        // Konstruktor koji učitava podatke iz CSV fajla
        public StudentDAO()
        {
            _storage = new Storage<Student>("studenti.csv");
            _studenti = new ObservableCollection<Student>(_storage.Load());

            // 1) Inicijalizuj liste da nikad nisu null
            foreach (var s in _studenti)
            {
                s.SpisakPolozenihIspita = s.SpisakPolozenihIspita ?? new List<Ocena>();
                s.SpisakNepolozenihIspita = s.SpisakNepolozenihIspita ?? new List<Predmet>();
            }

            // 2) Učitaj ocene (ako postoje) i popuni položene
            var dataFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            var oceneFilePath = Path.Combine(dataFolder, "ocene.csv");
            if (File.Exists(oceneFilePath))
            {
                var sveOcene = File.ReadAllLines(oceneFilePath)
                                   .Where(line => !string.IsNullOrWhiteSpace(line))
                                   .Select(Ocena.FromCSV)
                                   .ToList();

                foreach (var s in _studenti)
                    s.SpisakPolozenihIspita = sveOcene.Where(o => o.StudentID == s.ID).ToList();
            }
            else
            {
                // Ako nema fajla sa ocenama, svi su bez položenih
                foreach (var s in _studenti)
                    s.SpisakPolozenihIspita = new List<Ocena>();
            }

            // 3) UVEK izračunaj nepoložene (i kad nema ocena)
            var sviPredmeti = new PredmetDAO().GetAllPredmeti().ToList();  // već ima vezanog profesora
            foreach (var s in _studenti)
            {
                var sifrePolozenih = s.SpisakPolozenihIspita
                                        .Select(o => o.SifraPredmeta)
                                        .Where(x => !string.IsNullOrWhiteSpace(x))
                                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                s.SpisakNepolozenihIspita = sviPredmeti
                    .Where(p => p != null && !sifrePolozenih.Contains(p.SifraPredmeta))
                    .ToList();
            }

            _studenti.CollectionChanged += Studenti_CollectionChanged;
            _indeksDAO = new IndeksDAO();
            _adresaDAO = new AdresaDAO();
            _oceneDAO = new OceneDAO();
        }


        // Metoda koja se poziva kada dođe do promene u kolekciji
        private void Studenti_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Obavesti posmatrače ili osveži UI ako je neophodno
        }

        // Dodaj novog studenta
        public Student AddStudent(Student student)
        {
            _studenti.Add(student); // Dodajemo studenta u ObservableCollection
            Save(); // Snimamo ažuriranu listu u CSV fajl

            try
            {
                _indeksDAO.AddIndeks(student.BrojIndeksa); // Dodavanje indeksa iz objekta studenta
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom dodavanja indeksa: {ex.Message}");
            }

            try
            {
                _adresaDAO.AddAdresa(student.AdresaStanovanja); // Dodavanje adrese iz objekta studenta
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom dodavanja adrese: {ex.Message}");
            }

            return student;
        }


        // Ažuriraj postojećeg studenta na osnovu ID-a
        public Student? UpdateStudent(Student student)
        {
            Student? existingStudent = _studenti.FirstOrDefault(s => s.ID == student.ID);
            if (existingStudent == null) return null; // Ako student ne postoji, vraćamo null

            // Ažuriramo sve potrebne atribute
            existingStudent.Ime = student.Ime;
            existingStudent.Prezime = student.Prezime;
            existingStudent.BrojIndeksa = student.BrojIndeksa;
            existingStudent.DatumRodjenja = student.DatumRodjenja;
            existingStudent.AdresaStanovanja = student.AdresaStanovanja;
            existingStudent.KontaktTelefon = student.KontaktTelefon;
            existingStudent.EmailAdresa = student.EmailAdresa;
            existingStudent.Status = student.Status;
            existingStudent.SpisakPolozenihIspita = student.SpisakPolozenihIspita;
            existingStudent.SpisakNepolozenihIspita = student.SpisakNepolozenihIspita;


            try
            {
                _adresaDAO.UpdateAdresa(student.AdresaStanovanja);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom ažuriranja adrese: {ex.Message}");
            }

            try
            {
                _indeksDAO.UpdateIndeks(student.BrojIndeksa);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom ažuriranja indeksa: {ex.Message}");
            }


            Save(); // Snimamo ažuriranu listu u CSV fajl
            return existingStudent;
        }

        // Ukloni studenta iz liste po ID-u
        public Student? RemoveStudent(int id)
        {
            Student? student = _studenti.FirstOrDefault(s => s.ID == id);
            if (student == null)
                return null; // Ako student ne postoji, vraćamo null

            try
            {
                _oceneDAO.RemoveOceneByStudent(student.ID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja ocena za studenta {student.ID}: {ex.Message}");
            }

            try
            {
                _adresaDAO.RemoveAdresa(student.AdresaStanovanja);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja adrese: {ex.Message}");
            }

            try
            {
                _indeksDAO.RemoveIndeks(student.BrojIndeksa);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja indeksa: {ex.Message}");
            }





            _studenti.Remove(student); // Uklanjamo studenta iz kolekcije
            Save(); // Snimamo ažuriranu listu u CSV fajl
            return student;
        }



        // Vrati sve studente
        public ObservableCollection<Student> GetAllStudents()
        {
            return _studenti;
        }

        // Snimi trenutnu listu studenata u CSV fajl
        public void Save()
        {
            _storage.Save(_studenti.ToList()); // Snimamo listu u fajl
        }
    }
}
