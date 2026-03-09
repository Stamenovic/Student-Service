
using System;
using System.Windows;
using Grupica5.Controller;

namespace GUI.View
{
    public partial class PredmetiDelete : Window
    {
        private readonly PredmetiController _predmetiController;
        private readonly string _selectedPredmetSifra;

        public PredmetiDelete(string selectedPredmetSifra)
        {
            InitializeComponent();
            _predmetiController = new PredmetiController(); // Korišćenje kontrolera za upravljanje podacima
            _selectedPredmetSifra = selectedPredmetSifra;
        }

        // Klik na dugme za potvrdu
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Brisanje predmeta putem kontrolera
                var result = _predmetiController.DeletePredmet(_selectedPredmetSifra);

                if (result.Contains("Greška")) // Provera da li je došlo do greške
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close(); // Zatvori prozor nakon uspešnog brisanja
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Neočekivana greška: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Klik na dugme za odustajanje
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Zatvori prozor bez brisanja
        }
    }
}
