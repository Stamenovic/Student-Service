using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Grupica5.Controller;
using Grupica5.Model;

namespace GUI.View
{
    public partial class PredmetiEdit : Window
    {
        private readonly PredmetiController _predmetiController;
        private readonly ProfesoriController _profesoriController;
        private readonly Predmet _selectedPredmet;

        public PredmetiEdit(Predmet selectedPredmet)
        {
            InitializeComponent();
            _predmetiController = new PredmetiController();
            _profesoriController = new ProfesoriController();
            _selectedPredmet = selectedPredmet;

            LoadProfessors();
            PopulateFields();
        }

        // Učitavanje profesora u ComboBox
        private void LoadProfessors()
        {
            foreach (var profesor in _profesoriController.GetAllProfesori())
            {
                ProfesorComboBox.Items.Add(new ComboBoxItem
                {
                    Content = $"{profesor.Ime} {profesor.Prezime}",
                    Tag = profesor
                });
            }
        }

        // Popunjavanje polja sa informacijama o predmetu
        private void PopulateFields()
        {
            SifraPredmetaTextBox.Text = _selectedPredmet.SifraPredmeta;
            NazivPredmetaTextBox.Text = _selectedPredmet.NazivPredmeta;
            GodinaStudijaTextBox.Text = _selectedPredmet.GodinaStudije.ToString();
            ESPBTextBox.Text = _selectedPredmet.ESPBBodovi.ToString();

            var selectedSemestar = _selectedPredmet.Semestar == SemestarTip.Letnji ? "Letnji" : "Zimski";
            SemestarComboBox.SelectedItem = SemestarComboBox.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == selectedSemestar);

            var selectedProfesorItem = ProfesorComboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item =>
                ((Profesor)item.Tag).ID == _selectedPredmet.PredmetniProfesor?.ID);

            if (selectedProfesorItem != null)
            {
                ProfesorComboBox.SelectedItem = selectedProfesorItem;
            }
        }

        // Klik na dugme Potvrdi
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(GodinaStudijaTextBox.Text, out var godinaStudija))
                {
                    MessageBox.Show("Godina studija mora biti broj.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(ESPBTextBox.Text, out var espbBodovi))
                {
                    MessageBox.Show("ESPB bodovi moraju biti broj.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var sifraPredmeta = SifraPredmetaTextBox.Text;
                var nazivPredmeta = NazivPredmetaTextBox.Text;
                var semestar = SemestarComboBox.SelectedItem != null
                    ? (SemestarTip)Enum.Parse(typeof(SemestarTip), ((ComboBoxItem)SemestarComboBox.SelectedItem).Content.ToString())
                    : throw new Exception("Morate izabrati semestar.");

                var selectedProfesor = ProfesorComboBox.SelectedItem != null
                    ? (Profesor)((ComboBoxItem)ProfesorComboBox.SelectedItem).Tag
                    : throw new Exception("Morate izabrati profesora.");

                _selectedPredmet.SifraPredmeta = sifraPredmeta;
                _selectedPredmet.NazivPredmeta = nazivPredmeta;
                _selectedPredmet.Semestar = semestar;
                _selectedPredmet.GodinaStudije = godinaStudija;
                _selectedPredmet.ESPBBodovi = espbBodovi;
                _selectedPredmet.PredmetniProfesor = selectedProfesor;

                var result = _predmetiController.UpdatePredmet(_selectedPredmet);

                if (result.Contains("Greška"))
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Klik na dugme Odustani
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
