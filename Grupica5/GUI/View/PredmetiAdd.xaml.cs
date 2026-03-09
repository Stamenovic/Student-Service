using System;
using System.Windows;
using System.Windows.Controls;
using Grupica5.Controller;
using Grupica5.Model;

namespace GUI.View
{
    public partial class PredmetiAdd : Window
    {
        private readonly PredmetiController _predmetiController;
        private readonly ProfesoriController _profesoriController;

        public PredmetiAdd()
        {
            InitializeComponent();
            _predmetiController = new PredmetiController();
            _profesoriController = new ProfesoriController();
            LoadProfessors(); // Popunjavanje ComboBox-a profesorima
        }

        // Učitavanje svih profesora u ProfesorComboBox
        private void LoadProfessors()
        {
            foreach (var profesor in _profesoriController.GetAllProfesori())
            {
                ProfesorComboBox.Items.Add(new ComboBoxItem
                {
                    Content = $"{profesor.Ime} {profesor.Prezime}",
                    Tag = profesor // Čuvanje Profesor objekta u Tag
                });
            }
        }

        // Klik na dugme za potvrdu
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Prikupljanje podataka sa forme
                var sifraPredmeta = SifraPredmetaTextBox.Text;
                var nazivPredmeta = NazivPredmetaTextBox.Text;
                var semestarString = ((ComboBoxItem)SemestarComboBox.SelectedItem).Content.ToString();
                var semestar = semestarString == "Letnji" ? SemestarTip.Letnji : SemestarTip.Zimski;
                var godinaStudija = int.TryParse(GodinaStudijaTextBox.Text, out var godina) ? godina : 0;
                var espbBodovi = int.TryParse(ESPBTextBox.Text, out var espb) ? espb : 0;
                var selectedProfesor = (Profesor)((ComboBoxItem)ProfesorComboBox.SelectedItem).Tag;

                // Kreiranje novog predmeta
                var noviPredmet = new Predmet
                {
                    SifraPredmeta = sifraPredmeta,
                    NazivPredmeta = nazivPredmeta,
                    Semestar = semestar,
                    GodinaStudije = godinaStudija,
                    ESPBBodovi = espbBodovi,
                    PredmetniProfesor = selectedProfesor
                };

                // Dodavanje predmeta putem kontrolera
                var result = _predmetiController.AddPredmet(noviPredmet);

                if (result.Contains("Greška")) // Prikaz grešaka ako postoje
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close(); // Zatvaranje prozora nakon uspešnog dodavanja
                    if (Application.Current.MainWindow is MainWindow mainWindow)
                    {
                        mainWindow.LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Klik na dugme za odustajanje
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Zatvaranje prozora bez čuvanja
        }
    }
}
