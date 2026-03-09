using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Grupica5.Controller;
using Grupica5.Model;

namespace Gui.View
{
    public partial class ProfesorEdit : Window
    {
        private readonly ProfesoriController _profesoriController;
        private readonly PredmetiController _predmetiController;
        private Profesor _profesor;

        // Prikazni red za DataGrid (mapira imena polja na ona iz XAML-a)
        private class PredmetRow
        {
            public string SifraPredmeta { get; set; } = "";
            public string NazivPredmeta { get; set; } = "";
            public int GodinaStudija { get; set; } // <- XAML očekuje ovo ime
            public string Semestar { get; set; } = "";
            public Predmet Ref { get; set; }       // originalni predmet
        }

        private ObservableCollection<PredmetRow> _predmetiProfesora;

        public ProfesorEdit(Profesor profesor)
        {
            InitializeComponent();
            _profesoriController = new ProfesoriController();
            _predmetiController = new PredmetiController();
            _profesor = profesor;

            LoadProfesorData();
            LoadSubjectsTab();
        }

        // ------------------- INFO TAB (ostavljeno tvoje ponašanje) -------------------
        private void LoadProfesorData()
        {
            IDTextBox.Text = _profesor.ID.ToString();
            LastNameTextBox.Text = _profesor.Prezime;
            NameTextBox.Text = _profesor.Ime;
            BirthDatePicker.SelectedDate = _profesor.DatumRodjenja;
            StreetTextBox.Text = _profesor.AdresaStanovanja?.Ulica;
            NumberTextBox.Text = _profesor.AdresaStanovanja?.Broj.ToString();
            CityTextBox.Text = _profesor.AdresaStanovanja?.Grad;
            CountryTextBox.Text = _profesor.AdresaStanovanja?.Drzava;
            PhoneNumberTextBox.Text = _profesor.KontaktTelefon;
            EmailTextBox.Text = _profesor.EmailAdresa;
            TitleTextBox.Text = _profesor.Zvanje;
            WorkYearsTextBox.Text = _profesor.GodineStaza.ToString();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(WorkYearsTextBox.Text, out var godineStaza))
                {
                    MessageBox.Show("Godine staža moraju biti broj.", "Greška",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (!int.TryParse(NumberTextBox.Text, out var brojUlice))
                {
                    MessageBox.Show("Broj ulice mora biti broj.", "Greška",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _profesor.Prezime = LastNameTextBox.Text?.Trim();
                _profesor.Ime = NameTextBox.Text?.Trim();
                _profesor.DatumRodjenja = BirthDatePicker.SelectedDate ?? _profesor.DatumRodjenja;
                _profesor.AdresaStanovanja = new Adresa(
                    StreetTextBox.Text?.Trim(),
                    brojUlice,
                    CityTextBox.Text?.Trim(),
                    CountryTextBox.Text?.Trim()
                );
                _profesor.KontaktTelefon = PhoneNumberTextBox.Text?.Trim();
                _profesor.EmailAdresa = EmailTextBox.Text?.Trim();
                _profesor.Zvanje = TitleTextBox.Text?.Trim();
                _profesor.GodineStaza = godineStaza;

                var result = _profesoriController.UpdateProfesor(_profesor);

                if (result.Contains("Greška", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show(result, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške: {ex.Message}", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();

        // ------------------- PREDMETI TAB (8.21–8.23) -------------------
        private void LoadSubjectsTab()
        {
            var svi = _predmetiController.GetAllPredmeti();

            // Predmeti koje predaje ovaj profesor (po PredmetniProfesor)
            var moji = svi.Where(p => p?.PredmetniProfesor != null &&
                                      p.PredmetniProfesor.ID == _profesor.ID)
                          .ToList();

            _predmetiProfesora = new ObservableCollection<PredmetRow>(
                moji.Select(p => new PredmetRow
                {
                    SifraPredmeta = p.SifraPredmeta,
                    NazivPredmeta = p.NazivPredmeta,
                    GodinaStudija = p.GodinaStudije,            // mapiranje na naziv koji XAML očekuje
                    Semestar = p.Semestar.ToString(),
                    Ref = p
                })
            );

            SubjectsGrid.ItemsSource = _predmetiProfesora;
        }

        // 8.22 — Dodavanje predmeta profesoru (iz liste predmeta bez profesora)
        private void AddSubjectBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var svi = _predmetiController.GetAllPredmeti();

                // Dozvoljavamo dodavanje SAMO onih koji trenutno nemaju profesora,
                // jer validator u PredmetiController-u traži dodeljenog profesora.
                var dostupni = svi.Where(p => p.PredmetniProfesor == null)
                                  .OrderBy(p => p.NazivPredmeta)
                                  .ToList();

                if (!dostupni.Any())
                {
                    MessageBox.Show("Nema dostupnih predmeta za dodavanje.", "Info",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var izbor = ShowSelectDialog(dostupni);
                if (izbor == null) return;

                // Veži predmet za ovog profesora i sačuvaj kroz kontroler
                izbor.PredmetniProfesor = _profesor;
                var msg = _predmetiController.UpdatePredmet(izbor);

                if (msg.Contains("Greška", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(msg, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _predmetiProfesora.Add(new PredmetRow
                {
                    SifraPredmeta = izbor.SifraPredmeta,
                    NazivPredmeta = izbor.NazivPredmeta,
                    GodinaStudija = izbor.GodinaStudije,
                    Semestar = izbor.Semestar.ToString(),
                    Ref = izbor
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju predmeta: {ex.Message}", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 8.23 — Uklanjanje predmeta sa profesora (sa potvrdom)
        private void RemoveSubjectBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is not PredmetRow row)
            {
                MessageBox.Show("Označi predmet koji želiš da ukloniš.", "Info",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var res = MessageBox.Show("Da li ste sigurni?", "Ukloni predmet",
                                      MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (res != MessageBoxResult.OK) return;

            try
            {
                // Pokušaj da “odvežeš” predmet od profesora
                var predmet = row.Ref;
                predmet.PredmetniProfesor = null;

                var msg = _predmetiController.UpdatePredmet(predmet);

                if (msg.Contains("Greška", StringComparison.OrdinalIgnoreCase))
                {
                    // Ako validator ne dozvoljava predmet bez profesora,
                    // jasno obavesti korisnika (ovo je trenutno stanje tvoje validacije).
                    MessageBox.Show(
                        "Uklanjanje nije uspelo jer je u validaciji podešeno da svaki predmet mora imati profesora.\n" +
                        "Ako želiš da predmet može ostati bez profesora, treba ublažiti proveru u ValidatePredmet.",
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _predmetiProfesora.Remove(row);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri uklanjanju predmeta: {ex.Message}", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ------------------- Mini selekcioni dijalog (kôdom, bez novog XAML-a) -------------------
        private Predmet? ShowSelectDialog(List<Predmet> dostupni)
        {
            var win = new Window
            {
                Title = "Dodaj predmet",
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                Width = 520,
                Height = 420
            };

            var grid = new Grid { Margin = new Thickness(12) };
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var list = new ListBox { DisplayMemberPath = "Item2" }; // prikazni string
            var items = dostupni
                .Select(p => Tuple.Create(p, $"{p.SifraPredmeta} - {p.NazivPredmeta}"))
                .ToList();
            list.ItemsSource = items;

            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 12, 0, 0)
            };

            var ok = new Button { Content = "Potvrdi", Width = 110, Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = "Odustani", Width = 110 };

            ok.Click += (_, __) =>
            {
                if (list.SelectedItem is Tuple<Predmet, string> t)
                {
                    win.Tag = t.Item1;
                    win.DialogResult = true;
                }
                else
                {
                    MessageBox.Show("Izaberi predmet iz liste.", "Info",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            };
            cancel.Click += (_, __) => win.DialogResult = false;

            panel.Children.Add(ok);
            panel.Children.Add(cancel);

            grid.Children.Add(list);
            Grid.SetRow(panel, 1);
            grid.Children.Add(panel);

            win.Content = grid;

            return win.ShowDialog() == true ? win.Tag as Predmet : null;
        }
    }
}
