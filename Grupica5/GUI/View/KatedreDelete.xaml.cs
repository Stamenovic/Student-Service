using System.Windows;
using Grupica5.Controller;

namespace GUI.View
{
    public partial class KatedreDelete : Window
    {
        private readonly KatedraController _katedraController;
        private readonly string _sifra;

        public KatedreDelete(string sifraKatedre)
        {
            InitializeComponent();
            _katedraController = new KatedraController();
            _sifra = sifraKatedre;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            var result = _katedraController.DeleteKatedra(_sifra);
            if (result.Contains("Greška"))
            {
                MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
    }
}
