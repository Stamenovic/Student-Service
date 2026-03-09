using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Grupica5.Controller;
using Grupica5.Model;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GUI.View
{
    public partial class StudentEdit : Window
    {
        private readonly StudentController _studentController;
        private readonly Student _selectedStudent;

        public ObservableCollection<Ocena> PolozeniPredmeti { get; set; }
        public ObservableCollection<Predmet> NepolozeniPredmeti { get; set; }

        // ====== DODATO: predmet koji je izabran za polaganje (modal) ======
        private Predmet? _predmetZaPolaganje;

        public StudentEdit(Student selectedStudent)
        {
            InitializeComponent();
            _studentController = new StudentController();
            _selectedStudent = selectedStudent;
            UcitajPredmete();
            PopulateFields();
        }

        private void PopulateFields()
        {
            ImeTextBox.Text = _selectedStudent.Ime;
            PrezimeTextBox.Text = _selectedStudent.Prezime;
            BrojIndeksaTextBox.Text = _selectedStudent.BrojIndeksa.ToString();
            DatumRodjenjaDatePicker.SelectedDate = _selectedStudent.DatumRodjenja;
            AdresaTextBox.Text = _selectedStudent.AdresaStanovanja.ToString();
            KontaktTelefonTextBox.Text = _selectedStudent.KontaktTelefon;
            EmailAdresaTextBox.Text = _selectedStudent.EmailAdresa;

            StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => i.Content?.ToString() == _selectedStudent.Status.ToString());

            GodinaStudijaTextBox.Text = _selectedStudent.TrenutnaGodinaStudija.ToString();
            ProsekTextBox.Text = _selectedStudent.ProsecnaOcena.ToString("0.00");
        }

        private void UcitajPredmete()
        {
            var dataFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));

            // Svi predmeti
            var sviPredmeti = File.ReadAllLines(Path.Combine(dataFolder, "predmeti.csv"))
                                  .Select(l =>
                                  {
                                      var d = l.Split('|');
                                      var p = new Predmet();
                                      p.FromCSV(d);
                                      return p;
                                  })
                                  .ToList();

            // Sve ocene za ovog studenta
            var sveOcene = File.ReadAllLines(Path.Combine(dataFolder, "ocene.csv"))
                               .Select(Ocena.FromCSV)
                               .Where(o => o.StudentID == _selectedStudent.ID)
                               .ToList();

            // Upis naziva predmeta u ocene (radi prikaza)
            foreach (var o in sveOcene)
            {
                var pr = sviPredmeti.FirstOrDefault(p => p.SifraPredmeta == o.SifraPredmeta);
                if (pr != null) o.PredmetNaziv = pr.NazivPredmeta;
            }

            var sifrePolozenih = sveOcene.Select(o => o.SifraPredmeta).ToList();

            // UI kolekcije
            PolozeniPredmeti = new ObservableCollection<Ocena>(sveOcene);

            var nepList = sviPredmeti
                .Where(p => !sifrePolozenih.Contains(p.SifraPredmeta) &&
                            p.GodinaStudije <= _selectedStudent.TrenutnaGodinaStudija)
                .ToList();

            NepolozeniPredmeti = new ObservableCollection<Predmet>(nepList);

            // Model liste (DataGrid se NE vezuje direktno na njih)
            _selectedStudent.SpisakPolozenihIspita = sveOcene;
            _selectedStudent.SpisakNepolozenihIspita = nepList;

            // Bind na UI
            PolozeniPredmetiDataGrid.ItemsSource = PolozeniPredmeti;
            NepolozeniPredmetiDataGrid.ItemsSource = NepolozeniPredmeti;

            UpdateFooterTotals();
        }

        private void UpdateFooterTotals()
        {
            var dataFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            var predmetiPutanja = Path.Combine(dataFolder, "predmeti.csv");

            var sviPredmeti = File.ReadAllLines(predmetiPutanja)
                .Select(l =>
                {
                    var d = l.Split('|');
                    var p = new Predmet();
                    p.FromCSV(d);
                    return p;
                }).ToList();

            int ukupnoEspb = PolozeniPredmeti
                .Select(o => sviPredmeti.FirstOrDefault(p => p.SifraPredmeta == o.SifraPredmeta)?.ESPBBodovi ?? 0)
                .Sum();

            double prosek = _selectedStudent.ProsecnaOcena;

            AvgGradeText.Text = $"Prosečna ocena: {prosek:0.00}";
            TotalEspbText.Text = $"Ukupno ESPB: {ukupnoEspb}";
            ProsekTextBox.Text = prosek.ToString("0.00"); // da se poklopi i u Info tabu
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var noviIndeks = new Indeks(BrojIndeksaTextBox.Text.Trim());

                _selectedStudent.Ime = ImeTextBox.Text.Trim();
                _selectedStudent.Prezime = PrezimeTextBox.Text.Trim();
                _selectedStudent.DatumRodjenja = DatumRodjenjaDatePicker.SelectedDate ?? DateTime.Now;
                _selectedStudent.AdresaStanovanja = new Adresa(AdresaTextBox.Text.Trim());
                _selectedStudent.KontaktTelefon = KontaktTelefonTextBox.Text.Trim();
                _selectedStudent.EmailAdresa = EmailAdresaTextBox.Text.Trim();

                if (StatusComboBox.SelectedItem is ComboBoxItem cbi && cbi.Content != null)
                    _selectedStudent.Status = cbi.Content.ToString() == "Budžet" ? StatusStudenta.B : StatusStudenta.S;

                _selectedStudent.TrenutnaGodinaStudija = int.TryParse(GodinaStudijaTextBox.Text, out var g) ? g : 1;
                _selectedStudent.BrojIndeksa = noviIndeks;

                var result = _studentController.UpdateStudent(_selectedStudent);

                if (result.Contains("Greška"))
                    MessageBox.Show(result, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                {
                    MessageBox.Show("Student je uspešno ažuriran.", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ==========================
        // POLAGANJE – MODAL (NOVO)
        // ==========================

        // Otvori modal i popuni polja
        private void DodajUPolozene_Click(object sender, RoutedEventArgs e)
        {
            if (NepolozeniPredmetiDataGrid.SelectedItem is not Predmet selectedPredmet)
            {
                MessageBox.Show("Označi predmet u listi Nepoloženih.");
                return;
            }

            _predmetZaPolaganje = selectedPredmet;

            // popuni read-only polja u modalu
            DlgSifraText.Text = selectedPredmet.SifraPredmeta;
            DlgNazivText.Text = selectedPredmet.NazivPredmeta;
            DlgOcenaCombo.SelectedIndex = 0;             // default 6
            DlgDatumPicker.SelectedDate = DateTime.Today;

            PolaganjeOverlay.Visibility = Visibility.Visible;
        }

        // Potvrdi polaganje – dodaj ocenu, prebaci između tabela, upiši CSV
        private void PotvrdiPolaganje_Click(object sender, RoutedEventArgs e)
        {
            if (_predmetZaPolaganje == null)
            {
                OdustaniPolaganje_Click(sender, e);
                return;
            }

            if (DlgOcenaCombo.SelectedItem is not ComboBoxItem it ||
                !int.TryParse(it.Content?.ToString(), out int oc) ||
                oc < 6 || oc > 10)
            {
                MessageBox.Show("Izaberi ocenu (6–10).");
                return;
            }

            if (DlgDatumPicker.SelectedDate is null)
            {
                MessageBox.Show("Izaberi datum polaganja.");
                return;
            }

            var novaOcena = new Ocena
            {
                StudentID = _selectedStudent.ID,
                SifraPredmeta = _predmetZaPolaganje.SifraPredmeta,
                PredmetNaziv = _predmetZaPolaganje.NazivPredmeta,
                VrednostOcene = oc,
                DatumPolaganja = DlgDatumPicker.SelectedDate.Value
            };

            // UI – dodaj u položene (bez duplikata)
            if (!PolozeniPredmeti.Any(o => o.SifraPredmeta == novaOcena.SifraPredmeta))
                PolozeniPredmeti.Add(novaOcena);

            // UI – ukloni iz nepoloženih
            var nep = NepolozeniPredmeti.FirstOrDefault(p => p.SifraPredmeta == _predmetZaPolaganje.SifraPredmeta);
            if (nep != null) NepolozeniPredmeti.Remove(nep);

            // Model liste
            if (!_selectedStudent.SpisakPolozenihIspita.Any(o => o.SifraPredmeta == novaOcena.SifraPredmeta))
                _selectedStudent.SpisakPolozenihIspita.Add(novaOcena);
            _selectedStudent.SpisakNepolozenihIspita.RemoveAll(p => p.SifraPredmeta == _predmetZaPolaganje.SifraPredmeta);

            // Upis u ocene.csv
            var dataFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            var linija = $"{_selectedStudent.ID}|{_predmetZaPolaganje.SifraPredmeta}|{oc}|{novaOcena.DatumPolaganja:yyyy-MM-dd}";
            File.AppendAllText(Path.Combine(dataFolder, "ocene.csv"), linija + Environment.NewLine);

            UpdateFooterTotals();

            // zatvori modal
            _predmetZaPolaganje = null;
            PolaganjeOverlay.Visibility = Visibility.Collapsed;
        }

        // Odustani – samo zatvori modal
        private void OdustaniPolaganje_Click(object sender, RoutedEventArgs e)
        {
            _predmetZaPolaganje = null;
            PolaganjeOverlay.Visibility = Visibility.Collapsed;
        }

        // ==========================
        // /POLAGANJE – MODAL (NOVO)
        // ==========================

        private void UkloniIzPolozenih_Click(object sender, RoutedEventArgs e)
        {
            if (PolozeniPredmetiDataGrid.SelectedItem is not Ocena selectedOcena)
                return;

            var predmetZaVratiti = new Predmet
            {
                SifraPredmeta = selectedOcena.SifraPredmeta,
                NazivPredmeta = selectedOcena.PredmetNaziv
            };

            // u nepoložene (UI + model) — bez duplikata
            if (!NepolozeniPredmeti.Any(p => p.SifraPredmeta == predmetZaVratiti.SifraPredmeta))
                NepolozeniPredmeti.Add(predmetZaVratiti);
            if (!_selectedStudent.SpisakNepolozenihIspita.Any(p => p.SifraPredmeta == predmetZaVratiti.SifraPredmeta))
                _selectedStudent.SpisakNepolozenihIspita.Add(predmetZaVratiti);

            // iz položenih (UI + model)
            var oc = PolozeniPredmeti.FirstOrDefault(o => o.SifraPredmeta == selectedOcena.SifraPredmeta);
            if (oc != null) PolozeniPredmeti.Remove(oc);
            _selectedStudent.SpisakPolozenihIspita.RemoveAll(o => o.SifraPredmeta == selectedOcena.SifraPredmeta);

            // izbaci iz ocene.csv
            var folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            var path = Path.Combine(folder, "ocene.csv");
            var sve = File.ReadAllLines(path).ToList();
            sve = sve.Where(l =>
            {
                var d = l.Split('|');
                return !(d.Length >= 2 && d[0] == _selectedStudent.ID.ToString() && d[1] == selectedOcena.SifraPredmeta);
            }).ToList();
            File.WriteAllLines(path, sve);

            UpdateFooterTotals();
        }

        private void IzmeniOcenu_Click(object sender, RoutedEventArgs e)
        {
            if (PolozeniPredmetiDataGrid.SelectedItem is not Ocena selectedOcena)
            {
                MessageBox.Show("Molimo odaberite predmet iz liste Položenih predmeta.", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // (ostavljeno isto – tvoj postojeći dijalog)
            var unos = new UnosOcene();
            if (unos.ShowDialog() == true && unos.UnesenaOcena.HasValue)
            {
                selectedOcena.VrednostOcene = unos.UnesenaOcena.Value;

                var folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
                var path = Path.Combine(folder, "ocene.csv");
                var sve = File.ReadAllLines(path).ToList();
                var nova = $"{_selectedStudent.ID}|{selectedOcena.SifraPredmeta}|{selectedOcena.VrednostOcene}|{DateTime.Now:yyyy-MM-dd}";

                for (int i = 0; i < sve.Count; i++)
                {
                    var d = sve[i].Split('|');
                    if (d.Length >= 2 && d[0] == _selectedStudent.ID.ToString() && d[1] == selectedOcena.SifraPredmeta)
                    {
                        sve[i] = nova;
                        break;
                    }
                }
                File.WriteAllLines(path, sve);

                // Ocena je promenjena – osveži grid jer Ocena nema INotifyPropertyChanged
                PolozeniPredmetiDataGrid.Items.Refresh();
                UpdateFooterTotals();
            }
        }

        // ===== helper: učitaj sve predmete iz CSV (isti format kao drugde) =====
        private List<Predmet> GetSviPredmeti()
        {
            var dataFolder = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            var putanja = System.IO.Path.Combine(dataFolder, "predmeti.csv");

            return System.IO.File.ReadAllLines(putanja)
                .Select(linija =>
                {
                    var delovi = linija.Split('|');
                    var p = new Predmet();
                    p.FromCSV(delovi);
                    return p;
                })
                .ToList();
        }

        // ===== Nepoloženi: DODAJ =====
        private void DodajNepolozeni_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var sviPredmeti = GetSviPredmeti();

                // već položio
                var sifrePolozenih = PolozeniPredmeti
                    .Select(o => o.SifraPredmeta)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // već u nepoloženim (UI kolekcija)
                var sifreNepolozenih = NepolozeniPredmeti
                    .Select(p => p.SifraPredmeta)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // kandidati: nije položen, nije već u nepoloženim, i u okviru godine
                var kandidati = sviPredmeti
                    .Where(p =>
                        !sifrePolozenih.Contains(p.SifraPredmeta) &&
                        !sifreNepolozenih.Contains(p.SifraPredmeta) &&
                        p.GodinaStudije <= _selectedStudent.TrenutnaGodinaStudija)
                    .OrderBy(p => p.NazivPredmeta)
                    .ToList();

                if (kandidati.Count == 0)
                {
                    MessageBox.Show("Nema dostupnih predmeta koje student može da sluša.",
                                    "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // minimalistički picker bez novih xaml fajlova
                var pickWin = new Window
                {
                    Title = "Dodaj nepoloženi predmet",
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    ResizeMode = ResizeMode.NoResize
                };

                var list = new ListBox
                {
                    Width = 420,
                    Height = 300,
                    DisplayMemberPath = "NazivPredmeta",
                    ItemsSource = kandidati
                };

                var ok = new Button { Content = "Dodaj", IsDefault = true, Margin = new Thickness(6) };
                var cancel = new Button { Content = "Otkaži", IsCancel = true, Margin = new Thickness(6) };

                ok.Click += (_, __) => pickWin.DialogResult = true;

                var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                buttons.Children.Add(ok);
                buttons.Children.Add(cancel);

                var panel = new StackPanel { Margin = new Thickness(10) };
                panel.Children.Add(new TextBlock { Text = "Izaberi predmet:", Margin = new Thickness(0, 0, 0, 6) });
                panel.Children.Add(list);
                panel.Children.Add(buttons);

                pickWin.Content = panel;

                if (pickWin.ShowDialog() == true && list.SelectedItem is Predmet izabrani)
                {
                    // UI kolekcija
                    NepolozeniPredmeti.Add(izabrani);

                    // i studentska lista (ako je koristiš kasnije)
                    if (!_selectedStudent.SpisakNepolozenihIspita.Any(p => p.SifraPredmeta == izabrani.SifraPredmeta))
                        _selectedStudent.SpisakNepolozenihIspita.Add(izabrani);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju predmeta: {ex.Message}", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ===== Nepoloženi: OBRIŠI =====
        private void ObrisiNepolozeni_Click(object sender, RoutedEventArgs e)
        {
            if (NepolozeniPredmetiDataGrid.SelectedItem is not Predmet sel)
            {
                MessageBox.Show("Označi predmet u tabeli nepoloženih.", "Info",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // ukloni iz UI kolekcije
            var target = NepolozeniPredmeti.FirstOrDefault(p => p.SifraPredmeta == sel.SifraPredmeta);
            if (target != null) NepolozeniPredmeti.Remove(target);

            // ukloni i iz studentske liste (ako je koristiš)
            _selectedStudent.SpisakNepolozenihIspita
                ?.RemoveAll(p => p.SifraPredmeta == sel.SifraPredmeta);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
