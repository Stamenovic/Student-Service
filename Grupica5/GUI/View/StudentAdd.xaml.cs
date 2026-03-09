using System;
using System.Windows;
using System.Windows.Controls;
using Grupica5.Controller;
using Grupica5.Model;

namespace GUI.View
{
    public partial class StudentAdd : Window
    {

        private readonly StudentController _studentController;
        public Student NewStudent { get; private set; }

        public StudentAdd()
        {
            InitializeComponent();
            _studentController = new StudentController(); // Inicijalizacija kontrolera
        }



        // Klik na dugme za potvrdu (Confirm button click)
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var student = new Student
                {
                    Ime = ImeTextBox.Text.Trim(),
                    Prezime = PrezimeTextBox.Text.Trim(),
                    BrojIndeksa = new Indeks(BrojIndeksaTextBox.Text.Trim()),
                    DatumRodjenja = DatumRodjenjaDatePicker.SelectedDate ?? DateTime.Now,
                    AdresaStanovanja = new Adresa(
                                                    StreetTextBox.Text,
                                                    int.TryParse(NumberTextBox.Text, out var broj) ? broj : 0,
                                                    CityTextBox.Text,
                                                    CountryTextBox.Text),
                    KontaktTelefon = KontaktTelefonTextBox.Text.Trim(),
                    EmailAdresa = EmailAdresaTextBox.Text.Trim(),
                    Status = StatusComboBox.SelectedItem != null && ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString() == "Budžet"
                                ? StatusStudenta.B
                                : StatusStudenta.S,
                    TrenutnaGodinaStudija = int.TryParse(GodinaStudijaTextBox.Text, out var godina) ? godina : 1,
                    

                };

                var result = _studentController.AddStudent(student);

                if (result.Contains("Greška"))
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    MessageBox.Show("Student dodat. Proveri fajl indeksi.csv u folderu: Data");
                    NewStudent = student;
                    this.DialogResult = true;
                    this.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Neočekivana greška: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        // Klik na dugme za odustajanje (Cancel button click)
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Zatvaranje prozora bez dodavanja
        }
    }
}
