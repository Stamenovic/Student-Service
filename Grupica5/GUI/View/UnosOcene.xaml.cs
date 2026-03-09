using System;
using System.Windows;

namespace GUI.View
{
    public partial class UnosOcene : Window
    {
        public int? UnesenaOcena { get; private set; }

        public UnosOcene()
        {
            InitializeComponent();
            UnesenaOcena = null;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(OcenaTextBox.Text.Trim(), out var ocena) && ocena >= 6 && ocena <= 10)
            {
                UnesenaOcena = ocena;
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Unesite validnu ocenu između 6 i 10.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OtkaziButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
