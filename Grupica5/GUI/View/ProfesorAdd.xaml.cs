using System;
using System.Windows;
using Grupica5.Controller;
using Grupica5.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ProfesorAdd.xaml
    /// </summary>
    public partial class ProfesorAdd : Window
    {
        private readonly ProfesoriController _profesoriController;
        public Profesor NewProfesor { get; private set; }

        public ProfesorAdd()
        {
            InitializeComponent();
            _profesoriController = new ProfesoriController(); // Koristimo kontroler za validaciju i dodavanje
        }

        // Klik na dugme za potvrdu (Confirm button click)
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Prikupljanje podataka sa forme
                var profesor = new Profesor
                {
                    Ime = NameTextBox.Text,
                    Prezime = LastNameTextBox.Text,
                    DatumRodjenja = BirthDatePicker.SelectedDate ?? DateTime.Now, // Podrazumevana vrednost je trenutni datum
                    AdresaStanovanja = new Adresa(
                        StreetTextBox.Text,
                        int.TryParse(NumberTextBox.Text, out var broj) ? broj : 0,
                        CityTextBox.Text,
                        CountryTextBox.Text),
                    KontaktTelefon = PhoneNumberTextBox.Text,
                    EmailAdresa = EmailTextBox.Text,
                    Zvanje = TitleTextBox.Text,
                    GodineStaza = int.TryParse(WorkYearsTextBox.Text, out var staz) ? staz : 0
                };

                // Validacija i dodavanje profesora preko kontrolera
                var result = _profesoriController.AddProfesor(profesor);

                if (result.Contains("Greška")) // Ako ima grešaka
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.NewProfesor = profesor;              // Setuj dodatog profesora
                    this.DialogResult = true;                 // Označi da je dodavanje bilo uspešno
                    this.Close();                             // Zatvori prozor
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
