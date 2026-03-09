using System.Linq;
using System.Windows;
using System.Collections.ObjectModel;
using Grupica5.Model;
using Grupica5.Controller;
using System;
using System.Windows.Controls;

namespace GUI.View
{
    public partial class KatedreEdit : Window
    {
        private readonly KatedraController _katedraController;
        private readonly ProfesoriController _profesoriController;
        private readonly Katedra _original;
        private readonly ObservableCollection<Katedra> _katedreRef;

        public KatedreEdit(Katedra selectedKatedra, ObservableCollection<Katedra> katedreRef)
        {
            InitializeComponent();
            _katedraController = new KatedraController();
            _profesoriController = new ProfesoriController();
            _original = selectedKatedra;
            _katedreRef = katedreRef;

            LoadProfessors();
            PopulateFields();
        }

        private void LoadProfessors()
        {
            foreach (var profesor in _profesoriController.GetAllProfesori())
            {
                var item = new System.Windows.Controls.ComboBoxItem
                {
                    Content = $"{profesor.Ime} {profesor.Prezime}",
                    Tag = profesor
                };
                SefComboBox.Items.Add(item);
            }
        }

        private void PopulateFields()
        {
            SifraTextBox.Text = _original.SifraKatedre;
            NazivTextBox.Text = _original.NazivKatedre;

            // pokušaj da pronađeš stavku prema stringu "Ime Prezime"
            string sefImePrezime = _original.SefKatedre != null
                ? $"{_original.SefKatedre.Ime} {_original.SefKatedre.Prezime}"
                : string.Empty;

            var existing = SefComboBox.Items
                .OfType<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(i => (i.Content?.ToString() ?? "") == sefImePrezime);

            if (existing != null)
                SefComboBox.SelectedItem = existing;

        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            string newSifra = (SifraTextBox.Text ?? "").Trim();
            string newNaziv = (NazivTextBox.Text ?? "").Trim();

            // UZMI IZABRANOG ŠEFA KAO Profesor (ne string!)
            var it = SefComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            Profesor sefProfesor = it?.Tag as Profesor;

            if (string.IsNullOrWhiteSpace(newSifra) || string.IsNullOrWhiteSpace(newNaziv))
            {
                MessageBox.Show("Šifra i naziv su obavezni.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ako je promenjena šifra, proveri jedinstvenost
            if (!string.Equals(newSifra, _original.SifraKatedre, StringComparison.OrdinalIgnoreCase) &&
                _katedreRef.Any(k => string.Equals(k.SifraKatedre, newSifra, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Katedra sa ovom šifrom već postoji.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // napravi kopiju za update (Profesor objekat za SefKatedre)
            var updated = new Katedra
            {
                SifraKatedre = newSifra,
                NazivKatedre = newNaziv,
                SefKatedre = sefProfesor
            };

            var result = _katedraController.UpdateKatedra(updated);
            if (result.Contains("Greška"))
            {
                MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ažuriraj postojeći objekat da UI odmah vidi promene
            _original.SifraKatedre = updated.SifraKatedre;
            _original.NazivKatedre = updated.NazivKatedre;
            _original.SefKatedre = updated.SefKatedre;

            MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

    }
}
