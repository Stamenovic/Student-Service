using System;
using System.Windows;
using Grupica5.Controller;

namespace GUI.View
{
    public partial class StudentDelete : Window
    {
        private readonly StudentController _studentController;
        private readonly int _studentId;

        public StudentDelete(int studentId)
        {
            InitializeComponent();
            _studentController = new StudentController();
            _studentId = studentId;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = _studentController.DeleteStudent(_studentId);

                if (result.Contains("Greška"))
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Student je uspešno obrisan. Proveri fajl indeksi.csv u folderu: F:\\OiSiSi\\Projekat\\Update\\oisisi-2024-group-7-team-5\\Grupica5\\GUI\\Data", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Neočekivana greška: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
