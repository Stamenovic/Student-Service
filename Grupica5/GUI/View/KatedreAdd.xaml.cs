using System.Linq;
using System.Windows;
using System.Collections.ObjectModel;
using Grupica5.Model;
using Grupica5.Controller;
using System;

namespace GUI.View
{
    public partial class KatedreAdd : Window
    {
        private readonly KatedraController _katedraController;
        private readonly ProfesoriController _profesoriController;
        private readonly ObservableCollection<Katedra> _katedreRef;

        public KatedreAdd(ObservableCollection<Katedra> katedreRef)
        {
            InitializeComponent();
            _katedraController = new KatedraController();
            _profesoriController = new ProfesoriController();
            _katedreRef = katedreRef;

            LoadProfessors();
        }

        private void LoadProfessors()
        {
            // isti obrazac kao u PredmetiAdd: ComboBoxItem.Tag = Profesor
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

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            string sifra = (SifraTextBox.Text ?? "").Trim();
            string naziv = (NazivTextBox.Text ?? "").Trim();

            // UZMI IZABRANOG PROFESORA KAO OBJEKAT (ne string)
            var it = SefComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            Profesor sefProfesor = it?.Tag as Profesor;   // <- ključna izmena

            if (string.IsNullOrWhiteSpace(sifra) || string.IsNullOrWhiteSpace(naziv))
            {
                MessageBox.Show("Šifra i naziv su obavezni.", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_katedreRef.Any(k => string.Equals(k.SifraKatedre, sifra, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Katedra sa ovom šifrom već postoji.", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var nova = new Katedra
            {
                SifraKatedre = sifra,
                NazivKatedre = naziv,   // ako je u modelu "Naziv", zameni u Naziv
                SefKatedre = sefProfesor   // <- profesor objekat, NE string
            };

            var result = _katedraController.AddKatedra(nova);
            if (result.Contains("Greška"))
            {
                MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _katedreRef.Add(nova);

            MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();

            if (Application.Current.MainWindow is MainWindow mw)
                mw.LoadData();
        }


    }
}
