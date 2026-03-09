using System;
using System.Linq;
using System.Windows;
using Grupica5.Controller;
using Grupica5.Model;

namespace GUI.View
{
    public partial class ProfesorDelete : Window
    {
        private readonly ProfesoriController _profesoriController;
        private readonly int _profesorId;

        public ProfesorDelete(int profesorId)
        {
            InitializeComponent();
            _profesoriController = new ProfesoriController(); // Korišćenje kontrolera za rad sa podacima
            _profesorId = profesorId;
        }

        // Klik na dugme za potvrdu
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Brisanje profesora putem kontrolera
                var result = _profesoriController.DeleteProfesor(_profesorId);

                if (result.Contains("Greška"))
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);

                    if (Application.Current.MainWindow is MainWindow mainWindow)
                    {
                        var profesorToRemove = mainWindow.Profesori.FirstOrDefault(p => p.ID == _profesorId);
                        if (profesorToRemove != null)
                        {
                            mainWindow.Profesori.Remove(profesorToRemove);
                        }
                    }

                    this.Close();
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
            this.Close(); // Zatvori prozor bez brisanja
        }
    }
}
