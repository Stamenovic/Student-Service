using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Grupica5.DAO;
using Grupica5.Model;
using Gui.View;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Globalization;
using System.Text;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Data;
using GUI.View;
using GUI.Localization;

namespace GUI
{
    public partial class MainWindow : Window
    {
        private PredmetDAO _predmetDao;
        private ProfesorDAO _profesorDao;
        private StudentDAO _studentDao;
        private KatedraDAO _katedraDao;

        public ObservableCollection<Student> Studenti { get; set; }
        public ObservableCollection<Profesor> Profesori { get; set; }
        public ObservableCollection<Predmet> Predmeti { get; set; }
        public ObservableCollection<Katedra> Katedre { get; set; }

        public event Action? DataReloaded;

        private readonly DispatcherTimer _clock = new();

        // --- Sort & paging (Studenti) ---
        private const int PageSize = 16;
        private string _currentQuery = string.Empty;
        private int _pageStudents = 0;
        private string _sortPropStudents = null;
        private ListSortDirection _sortDirStudents = ListSortDirection.Ascending;

        // --- Sort & paging (Profesori) ---
        private int _pageProfesori = 0;
        private string _sortPropProfesori = null;
        private ListSortDirection _sortDirProfesori = ListSortDirection.Ascending;

        // --- Sort & paging (Predmeti) ---
        private int _pagePredmeti = 0;
        private string _sortPropPredmeti = null;
        private ListSortDirection _sortDirPredmeti = ListSortDirection.Ascending;

        // --- Sort & paging (Katedre) ---
        private int _pageKatedre = 0;
        private string _sortPropKatedre = null;
        private ListSortDirection _sortDirKatedre = ListSortDirection.Ascending;

        private void RefreshDaos()
        {
            _predmetDao = new PredmetDAO();
            _profesorDao = new ProfesorDAO();
            _studentDao = new StudentDAO();
            _katedraDao = new KatedraDAO();
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            RefreshDaos();

            // inicijalno ažuriranje
            DateTimeText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            UpdateStatusBarText();

            // sat na minut (da ne "treperi")
            _clock.Interval = TimeSpan.FromMinutes(1);
            _clock.Tick += (_, __) => DateTimeText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            _clock.Start();

            Loaded += (_, __) =>
            {
                LoadData();
                UpdateStatusBarText();
            };

            // Reset pretrage pri promeni taba
            MainTabControl.SelectionChanged += (s, e) =>
            {
                SearchTextBox.Text = string.Empty;
                _pageStudents = 0;
                _pageProfesori = 0;
                _pagePredmeti = 0;
                _pageKatedre = 0;
                LoadData();
            };
        }

        private void LangSr_Click(object sender, RoutedEventArgs e)
        {
            LocalizationManager.SetLanguage("sr");
             
        }

        private void LangEn_Click(object sender, RoutedEventArgs e)
        {
            LocalizationManager.SetLanguage("en");
            
        }

        // Učitavanje podataka
        public void LoadData()
        {
            Profesori = new ObservableCollection<Profesor>(_profesorDao.GetAllProfesori());
            ProfesoriDataGrid.ItemsSource = Profesori;

            Predmeti = new ObservableCollection<Predmet>(_predmetDao.GetAllPredmeti());
            PredmetiDataGrid.ItemsSource = Predmeti;

            Studenti = new ObservableCollection<Student>(_studentDao.GetAllStudents());
            StudentiDataGrid.ItemsSource = Studenti;

            Katedre = new ObservableCollection<Katedra>(_katedraDao.GetAllKatedre());
            KatedreDataGrid.ItemsSource = Katedre;

            if (MainTabControl.SelectedItem == StudentiTab) RefreshStudentsGrid();
            else if (MainTabControl.SelectedItem == ProfesoriTab) RefreshProfesoriGrid();
            else if (MainTabControl.SelectedItem == PredmetiTab) RefreshPredmetiGrid();
            else if (MainTabControl.SelectedItem == KatedreTab) RefreshKatedreGrid();

            DataReloaded?.Invoke();
        }

        // Open meniji
        private void OpenStudentiMenuItem_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = StudentiTab;
        private void OpenProfesoriMenuItem_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = ProfesoriTab;
        private void OpenPredmetiMenuItem_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = PredmetiTab;
        private void OpenKatedreMenuItem_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = KatedreTab;

        // Add
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                var w = new ProfesorAdd();
                w.ShowDialog();
                ReapplySearchOrReload();
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                var w = new PredmetiAdd();
                w.ShowDialog();
                LoadData();
            }
            else if (selectedTab.Header?.ToString() == "Studenti")
            {
                var w = new StudentAdd { Owner = this };
                if (w.ShowDialog() == true)
                {
                    _pageStudents = 0;
                    ReapplySearchOrReload();
                }
            }
            else if (selectedTab.Header?.ToString() == "Katedre")
            {
                var w = new KatedreAdd(Katedre) { Owner = this };
                if (w.ShowDialog() == true)
                {
                    _pageKatedre = 0;
                    ReapplySearchOrReload();
                }
            }


        }

        // File > New
        private void NewMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab != null)
            {
                if (selectedTab.Header?.ToString() == "Profesori")
                {
                    var w = new ProfesorAdd(); w.ShowDialog();
                }
                else if (selectedTab.Header?.ToString() == "Predmeti")
                {
                    var w = new PredmetiAdd(); w.ShowDialog();
                }
            }
            LoadData();
        }

        // Edit
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor p)
                {
                    var w = new ProfesorEdit(p);
                    w.ShowDialog();
                    if (w.DialogResult == true) ProfesoriDataGrid.Items.Refresh();
                }
                else MessageBox.Show("Please select a professor to edit.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet pr)
                {
                    var w = new PredmetiEdit(pr);
                    w.ShowDialog();
                }
                else MessageBox.Show("Please select a subject to edit.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);

                LoadData();
            }
            else if (selectedTab.Header?.ToString() == "Studenti")
            {
                if (StudentiDataGrid.SelectedItem is Student s)
                {
                    var w = new StudentEdit(s) { Owner = this };
                    if (w.ShowDialog() == true)
                    {
                        _pageStudents = 0;
                        ReapplySearchOrReload();
                    }
                }
            }
            else if (selectedTab.Header?.ToString() == "Katedre")
            {
                if (KatedreDataGrid.SelectedItem is Katedra k)
                {
                    var w = new KatedreEdit(k, Katedre) { Owner = this };
                    if (w.ShowDialog() == true)
                    {
                        _pageKatedre = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi katedru za izmenu.", "Info");
            }

        }

        private void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor p)
                {
                    var w = new ProfesorEdit(p);
                    w.ShowDialog();
                }
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet pr)
                {
                    var w = new PredmetiEdit(pr);
                    w.ShowDialog();
                }
            }
            LoadData();
        }

        // Delete
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor p)
                {
                    var w = new ProfesorDelete(p.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a professor to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet pr)
                {
                    var w = new PredmetiDelete(pr.SifraPredmeta);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a subject to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Studenti")
            {
                if (StudentiDataGrid.SelectedItem is Student s)
                {
                    var w = new StudentDelete(s.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a student to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Katedre")
            {
                if (KatedreDataGrid.SelectedItem is Katedra k)
                {
                    var w = new KatedreDelete(k.SifraKatedre) { Owner = this };
                    if (w.ShowDialog() == true)
                    {
                        _pageKatedre = 0;
                        ReapplySearchOrReload();
                    }
                }
                else
                {
                    MessageBox.Show("Označi katedru za brisanje.", "Info",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor p)
                {
                    var w = new ProfesorDelete(p.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a professor to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet pr)
                {
                    var w = new PredmetiDelete(pr.SifraPredmeta);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a subject to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Studenti")
            {
                if (StudentiDataGrid.SelectedItem is Student s)
                {
                    var w = new StudentDelete(s.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a student to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // Save
        private void SaveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _profesorDao.Save();
                _predmetDao.Save();
                // Ako KatedraDAO ima Save():
                try { _katedraDao.Save(); } catch { /* ignoriši ako nije implementirano */ }

                MessageBox.Show("Data has been successfully saved!", "Success",
                                 MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error occurred while saving: {ex.Message}", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Enter u search polju
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                SearchButton_Click(sender, e);
        }

        // Klik na lupicu
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string query = (SearchTextBox.Text ?? string.Empty).Trim();

            if (MainTabControl.SelectedItem == StudentiTab)
            {
                _currentQuery = query;
                _pageStudents = 0;
                RefreshStudentsGrid();
                return;
            }

            if (MainTabControl.SelectedItem == ProfesoriTab)
            {
                _currentQuery = query;
                _pageProfesori = 0;
                RefreshProfesoriGrid();
                return;
            }

            if (MainTabControl.SelectedItem == PredmetiTab)
            {
                _currentQuery = query;
                _pagePredmeti = 0;
                RefreshPredmetiGrid();
                return;
            }

            if (MainTabControl.SelectedItem == KatedreTab)
            {
                _currentQuery = query;
                _pageKatedre = 0;
                RefreshKatedreGrid();
                return;
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                var view = CollectionViewSource.GetDefaultView(StudentiDataGrid.ItemsSource);
                if (view != null) view.Filter = null;
                LoadData();
                return;
            }
        }

        // ===== Helpers za pretragu (accent-insensitive, case-insensitive) =====
        private static string Fold(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;

            s = s.Trim();
            var norm = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(capacity: norm.Length);
            foreach (var ch in norm)
            {
                var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat != UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToLowerInvariant(ch));
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static bool ContainsLike(string hay, string needle)
        {
            return Fold(hay).Contains(Fold(needle));
        }
        private static string SefFullName(Katedra k)
        {
            // Zaštita od null-a
            var p = k?.SefKatedre;
            if (p == null) return string.Empty;
            return $"{p.Ime} {p.Prezime}";
        }


        // ====== pipeline: FILTER + SORT + PAGE (Studenti) ======
        private IEnumerable<Student> FilterStudentsLinq(IEnumerable<Student> source, string query)
        {
            query = (query ?? "").Trim();
            if (string.IsNullOrWhiteSpace(query)) return source;

            var parts = query.Split(',').Select(p => p.Trim()).Where(p => p != "").ToArray();
            bool Like(string hay, string needle) => ContainsLike(hay, needle);

            return source.Where(s =>
            {
                if (parts.Length == 1)
                    return Like(s.Prezime, parts[0]);
                else if (parts.Length == 2)
                {
                    string a = parts[0], b = parts[1];
                    return (Like(s.Prezime, a) && Like(s.Ime, b)) || (Like(s.Ime, a) && Like(s.Prezime, b));
                }
                else
                {
                    string indeks = parts.ElementAtOrDefault(0) ?? "";
                    string ime = parts.ElementAtOrDefault(1) ?? "";
                    string prez = parts.ElementAtOrDefault(2) ?? "";
                    return Like(s.BrojIndeksa?.ToString(), indeks) && Like(s.Ime, ime) && Like(s.Prezime, prez);
                }
            });
        }

        private IEnumerable<Student> SortStudentsLinq(IEnumerable<Student> data)
        {
            if (string.IsNullOrEmpty(_sortPropStudents)) return data;

            IOrderedEnumerable<Student> ordered = _sortPropStudents switch
            {
                "BrojIndeksa" => data.OrderBy(s => s.BrojIndeksa?.ToString(), StringComparer.OrdinalIgnoreCase),
                "Ime" => data.OrderBy(s => s.Ime, StringComparer.OrdinalIgnoreCase),
                "Prezime" => data.OrderBy(s => s.Prezime, StringComparer.OrdinalIgnoreCase),
                "TrenutnaGodinaStudija" => data.OrderBy(s => s.TrenutnaGodinaStudija),
                "Status" => data.OrderBy(s => s.Status.ToString(), StringComparer.OrdinalIgnoreCase),
                "ProsecnaOcena" => data.OrderBy(s => s.ProsecnaOcena),
                _ => data.OrderBy(s => 0)
            };

            if (_sortDirStudents == ListSortDirection.Descending)
                ordered = ordered.Reverse().OrderBy(_ => 0);

            return ordered;
        }

        private (int total, IList<T> page) Page<T>(IEnumerable<T> data, int pageIndex)
        {
            var list = data.ToList();
            int total = list.Count;
            var slice = list.Skip(pageIndex * PageSize).Take(PageSize).ToList();
            return (total, slice);
        }

        private void RefreshStudentsGrid()
        {
            var filtered = FilterStudentsLinq(Studenti, _currentQuery);
            var sorted = SortStudentsLinq(filtered);
            var (total, page) = Page(sorted, _pageStudents);
            StudentiDataGrid.ItemsSource = page;

            if (PageInfoText_Students != null)
            {
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                int cur = Math.Min(_pageStudents + 1, totalPages);
                PageInfoText_Students.Text = $"Strana {cur}/{totalPages} — {total} stavki";
            }
            if (PrevPageButton_Students != null) PrevPageButton_Students.IsEnabled = _pageStudents > 0;
            if (NextPageButton_Students != null) NextPageButton_Students.IsEnabled = ((_pageStudents + 1) * PageSize) < total;
        }

        private void StudentiDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;
            var column = e.Column;
            var prop = column.SortMemberPath;

            var nextDir = (column.SortDirection != ListSortDirection.Ascending)
                            ? ListSortDirection.Ascending
                            : ListSortDirection.Descending;

            _sortPropStudents = prop;
            _sortDirStudents = nextDir;

            foreach (var c in ((DataGrid)sender).Columns) c.SortDirection = null;
            column.SortDirection = nextDir;

            _pageStudents = 0;
            RefreshStudentsGrid();
        }

        private void PrevPageButton_Students_Click(object sender, RoutedEventArgs e)
        {
            if (_pageStudents > 0) { _pageStudents--; RefreshStudentsGrid(); }
        }
        private void NextPageButton_Students_Click(object sender, RoutedEventArgs e)
        {
            _pageStudents++; RefreshStudentsGrid();
        }

        // ====== PROFESORI: filter + sort + page ======
        private IEnumerable<Profesor> FilterProfesoriLinq(IEnumerable<Profesor> source, string query)
        {
            query = (query ?? "").Trim();
            if (string.IsNullOrWhiteSpace(query)) return source;
            return source.Where(p => ContainsLike(p.Prezime, query) || ContainsLike(p.Ime, query));
        }

        private IEnumerable<Profesor> SortProfesoriLinq(IEnumerable<Profesor> data)
        {
            if (string.IsNullOrEmpty(_sortPropProfesori)) return data;

            IOrderedEnumerable<Profesor> ordered = _sortPropProfesori switch
            {
                "Ime" => data.OrderBy(p => p.Ime, StringComparer.OrdinalIgnoreCase),
                "Prezime" => data.OrderBy(p => p.Prezime, StringComparer.OrdinalIgnoreCase),
                "Zvanje" => data.OrderBy(p => p.Zvanje, StringComparer.OrdinalIgnoreCase),
                "EmailAdresa" => data.OrderBy(p => p.EmailAdresa, StringComparer.OrdinalIgnoreCase),
                _ => data.OrderBy(p => 0)
            };

            if (_sortDirProfesori == ListSortDirection.Descending)
                ordered = ordered.Reverse().OrderBy(_ => 0);

            return ordered;
        }

        private void RefreshProfesoriGrid()
        {
            var filtered = FilterProfesoriLinq(Profesori, _currentQuery);
            var sorted = SortProfesoriLinq(filtered);
            var (total, page) = Page(sorted, _pageProfesori);
            ProfesoriDataGrid.ItemsSource = page;

            if (PageInfoText_Profesori != null)
            {
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                int cur = Math.Min(_pageProfesori + 1, totalPages);
                PageInfoText_Profesori.Text = $"Strana {cur}/{totalPages} — {total} stavki";
            }

            if (PrevPageButton_Profesori != null) PrevPageButton_Profesori.IsEnabled = _pageProfesori > 0;
            if (NextPageButton_Profesori != null) NextPageButton_Profesori.IsEnabled = ((_pageProfesori + 1) * PageSize) < total;
        }

        private void ProfesoriDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var column = e.Column;
            var prop = column.SortMemberPath;

            var nextDir = (column.SortDirection != ListSortDirection.Ascending)
                            ? ListSortDirection.Ascending
                            : ListSortDirection.Descending;

            _sortPropProfesori = prop;
            _sortDirProfesori = nextDir;

            foreach (var c in ((DataGrid)sender).Columns) c.SortDirection = null;
            column.SortDirection = nextDir;

            _pageProfesori = 0;
            RefreshProfesoriGrid();
        }

        private void PrevPageButton_Profesori_Click(object sender, RoutedEventArgs e)
        {
            if (_pageProfesori > 0) { _pageProfesori--; RefreshProfesoriGrid(); }
        }
        private void NextPageButton_Profesori_Click(object sender, RoutedEventArgs e)
        {
            _pageProfesori++; RefreshProfesoriGrid();
        }

        // ====== PREDMETI: filter + sort + page ======
        private IEnumerable<Predmet> FilterPredmetiLinq(IEnumerable<Predmet> source, string query)
        {
            query = (query ?? "").Trim();
            if (string.IsNullOrWhiteSpace(query)) return source;
            return source.Where(pr => ContainsLike(pr.NazivPredmeta, query) || ContainsLike(pr.SifraPredmeta, query));
        }

        private IEnumerable<Predmet> SortPredmetiLinq(IEnumerable<Predmet> data)
        {
            if (string.IsNullOrEmpty(_sortPropPredmeti)) return data;

            IOrderedEnumerable<Predmet> ordered = _sortPropPredmeti switch
            {
                "SifraPredmeta" => data.OrderBy(pr => pr.SifraPredmeta, StringComparer.OrdinalIgnoreCase),
                "NazivPredmeta" => data.OrderBy(pr => pr.NazivPredmeta, StringComparer.OrdinalIgnoreCase),
                "ESPBBodovi" => data.OrderBy(pr => pr.ESPBBodovi),
                "GodinaStudije" => data.OrderBy(pr => pr.GodinaStudije),
                "Semestar" => data.OrderBy(pr => pr.Semestar),
                _ => data.OrderBy(pr => 0)
            };

            if (_sortDirPredmeti == ListSortDirection.Descending)
                ordered = ordered.Reverse().OrderBy(_ => 0);

            return ordered;
        }

        private void RefreshPredmetiGrid()
        {
            var filtered = FilterPredmetiLinq(Predmeti, _currentQuery);
            var sorted = SortPredmetiLinq(filtered);
            var (total, page) = Page(sorted, _pagePredmeti);

            PredmetiDataGrid.ItemsSource = page;

            if (PageInfoText_Predmeti != null)
            {
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                int cur = Math.Min(_pagePredmeti + 1, totalPages);
                PageInfoText_Predmeti.Text = $"Strana {cur}/{totalPages} — {total} stavki";
            }

            if (PrevPageButton_Predmeti != null) PrevPageButton_Predmeti.IsEnabled = _pagePredmeti > 0;
            if (NextPageButton_Predmeti != null) NextPageButton_Predmeti.IsEnabled = ((_pagePredmeti + 1) * PageSize) < total;
        }

        private void PredmetiDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var column = e.Column;
            var prop = column.SortMemberPath;

            var nextDir = (column.SortDirection != ListSortDirection.Ascending)
                            ? ListSortDirection.Ascending
                            : ListSortDirection.Descending;

            _sortPropPredmeti = prop;
            _sortDirPredmeti = nextDir;

            foreach (var c in ((DataGrid)sender).Columns) c.SortDirection = null;
            column.SortDirection = nextDir;

            _pagePredmeti = 0;
            RefreshPredmetiGrid();
        }

        private void PrevPageButton_Predmeti_Click(object sender, RoutedEventArgs e)
        {
            if (_pagePredmeti > 0) { _pagePredmeti--; RefreshPredmetiGrid(); }
        }
        private void NextPageButton_Predmeti_Click(object sender, RoutedEventArgs e)
        {
            _pagePredmeti++; RefreshPredmetiGrid();
        }

        // ====== KATEDRE: filter + sort + page ======
        private IEnumerable<Katedra> FilterKatedreLinq(IEnumerable<Katedra> source, string query)
        {
            query = (query ?? "").Trim();
            if (string.IsNullOrWhiteSpace(query)) return source;
            return source.Where(k =>
               
                ContainsLike(k.NazivKatedre ?? "", query) ||
                ContainsLike(k.SifraKatedre ?? "", query) ||
                ContainsLike(k.SefImePrezime ?? "", query)  


            );

        }

        private IEnumerable<Katedra> SortKatedreLinq(IEnumerable<Katedra> data)
        {
            if (string.IsNullOrEmpty(_sortPropKatedre)) return data;

            bool asc = _sortDirKatedre == ListSortDirection.Ascending;

            switch (_sortPropKatedre)
            {
                case "SifraKatedre":
                    return asc
                        ? data.OrderBy(k => k.SifraKatedre, StringComparer.OrdinalIgnoreCase)
                        : data.OrderByDescending(k => k.SifraKatedre, StringComparer.OrdinalIgnoreCase);

                case "Naziv":
                case "NazivKatedre":   // pokriven i slučaj ako koristiš NazivKatedre
                    return asc
                        ? data.OrderBy(k => k.NazivKatedre ?? k.NazivKatedre, StringComparer.OrdinalIgnoreCase)
                        : data.OrderByDescending(k => k.NazivKatedre ?? k.NazivKatedre, StringComparer.OrdinalIgnoreCase);

                case "SefImePrezime":
                    return asc
                        ? data.OrderBy(k => k.SefImePrezime, StringComparer.OrdinalIgnoreCase)
                        : data.OrderByDescending(k => k.SefImePrezime, StringComparer.OrdinalIgnoreCase);


                default:
                    // stabilan fallback: ne sortiraj (vrati redosled)
                    return data;
            }
        }


        private void RefreshKatedreGrid()
        {
            var filtered = FilterKatedreLinq(Katedre, _currentQuery);
            var sorted = SortKatedreLinq(filtered);
            var (total, page) = Page(sorted, _pageKatedre);

            KatedreDataGrid.ItemsSource = page;

            if (PageInfoText_Katedre != null)
            {
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                int cur = Math.Min(_pageKatedre + 1, totalPages);
                PageInfoText_Katedre.Text = $"Strana {cur}/{totalPages} — {total} stavki";
            }

            if (PrevPageButton_Katedre != null) PrevPageButton_Katedre.IsEnabled = _pageKatedre > 0;
            if (NextPageButton_Katedre != null) NextPageButton_Katedre.IsEnabled = ((_pageKatedre + 1) * PageSize) < total;
        }

        private void KatedreDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var column = e.Column;
            var prop = column.SortMemberPath;

            var nextDir = (column.SortDirection != ListSortDirection.Ascending)
                            ? ListSortDirection.Ascending
                            : ListSortDirection.Descending;

            _sortPropKatedre = prop;
            _sortDirKatedre = nextDir;

            foreach (var c in ((DataGrid)sender).Columns) c.SortDirection = null;
            column.SortDirection = nextDir;

            _pageKatedre = 0;
            RefreshKatedreGrid();
        }

        private void PrevPageButton_Katedre_Click(object sender, RoutedEventArgs e)
        {
            if (_pageKatedre > 0) { _pageKatedre--; RefreshKatedreGrid(); }
        }
        private void NextPageButton_Katedre_Click(object sender, RoutedEventArgs e)
        {
            _pageKatedre++; RefreshKatedreGrid();
        }

        // About
        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            string aboutText =
                "Studentska služba - Verzija 1.0\n\n" +
                "Opis: Aplikacija za upravljanje studentima, profesorima, predmetima i katedrama " +
                "namijenjena referentima studentske službe Fakulteta tehničkih nauka.\n\n" +
                "Autori:\n" +
                "Boris Lahoš - Student Računarstva i automatike, zainteresovan za programiranje i sigurnosne sisteme.\n" +
                "Anja Stamenović- Student Računarstva i automatike, zainteresovana potajno u Borisa kao i programiranje.";

            MessageBox.Show(aboutText, "O aplikaciji", MessageBoxButton.OK, MessageBoxImage.Information);

            MessageBox.Show("Studentska služba - Verzija 1.0. " +
                             "\nAutori: \n\tAnja Stamenović RA203/2021 \n\tBoris Lahoš RA168/2022 .",
                            "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddSubjectsToKatedra_Click(object sender, RoutedEventArgs e)
        {
            var k = (Katedra)KatedreDataGrid.SelectedItem;
            if (k == null)
            {
                MessageBox.Show("Označite katedru u tabeli.", "Info",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            var dlg = new KatedraDodajPredmete(k, Predmeti, Profesori) { Owner = this };


            dlg.ShowDialog();

            
            LoadData();
        }


        // Close the application
        private void CloseMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Studenska Sluzba + Vreme 
        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl) UpdateStatusBarText();
        }

        private void UpdateStatusBarText()
        {
            if (MainTabControl.SelectedItem is TabItem tab)
                AppStatusText.Text = $"Studentska služba - {tab.Header}";
        }

        // File New
        private void OpenAddDialogForActiveTab()
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            var header = selectedTab.Header?.ToString();

            if (header == "Profesori")
            {
                var w = new ProfesorAdd();
                w.ShowDialog();
                ReapplySearchOrReload();
            }
            else if (header == "Predmeti")
            {
                var win = new PredmetiAdd();
                if (win.ShowDialog() == true)
                    LoadData();
            }
            else if (header == "Studenti")
            {
                var win = new StudentAdd { Owner = this };
                if (win.ShowDialog() == true)
                {
                    _pageStudents = 0;
                    ReapplySearchOrReload();
                }
            }
            else if (header == "Katedre")
            {
                var win = new KatedreAdd(Katedre) { Owner = this };
                if (win.ShowDialog() == true)
                {
                    _pageKatedre = 0;
                    ReapplySearchOrReload();
                }
            }

        }

        private void NewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenAddDialogForActiveTab();
        }

        // File Edit
        private void OpenEditDialogForActiveTab()
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            var header = selectedTab.Header?.ToString();

            if (header == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor prof)
                {
                    var win = new ProfesorEdit(prof) { Owner = this };
                    if (win.ShowDialog() == true)
                    {
                        _pageProfesori = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi profesora za izmenu.", "Info");
            }
            else if (header == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet predmet)
                {
                    var win = new PredmetiEdit(predmet) { Owner = this };
                    if (win.ShowDialog() == true)
                    {
                        _pagePredmeti = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi predmet za izmenu.", "Info");
            }
            else if (header == "Studenti")
            {
                if (StudentiDataGrid.SelectedItem is Student student)
                {
                    var win = new StudentEdit(student) { Owner = this };
                    if (win.ShowDialog() == true)
                    {
                        _pageStudents = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi studenta za izmenu.", "Info");
            }
            else if (header == "Katedre")
            {
                if (KatedreDataGrid.SelectedItem is Katedra k)
                {
                    var win = new KatedreEdit(k, Katedre) { Owner = this };
                    if (win.ShowDialog() == true)
                    {
                        _pageKatedre = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi katedru za izmenu.", "Info");
            }
            else if (header == "Katedre")
            {
                if (KatedreDataGrid.SelectedItem is Katedra k)
                {
                    var win = new KatedreEdit(k, Katedre) { Owner = this };
                    if (win.ShowDialog() == true)
                    {
                        _pageKatedre = 0;
                        ReapplySearchOrReload();
                    }
                }
                else MessageBox.Show("Označi katedru za izmenu.", "Info");
            }

        }

        private void EditCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenEditDialogForActiveTab();
        }

        // FIle Delete
        private void OpenDeleteDialogForActiveTab()
        {
            var selectedTab = MainTabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            var header = selectedTab.Header?.ToString();

            if (selectedTab.Header?.ToString() == "Profesori")
            {
                if (ProfesoriDataGrid.SelectedItem is Profesor p)
                {
                    var w = new ProfesorDelete(p.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a professor to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Predmeti")
            {
                if (PredmetiDataGrid.SelectedItem is Predmet pr)
                {
                    var w = new PredmetiDelete(pr.SifraPredmeta);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a subject to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Studenti")
            {
                if (StudentiDataGrid.SelectedItem is Student s)
                {
                    var w = new StudentDelete(s.ID);
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a student to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (selectedTab.Header?.ToString() == "Katedre")
            {
                if (KatedreDataGrid.SelectedItem is Katedra k)
                {
                    var w = new KatedreDelete(k.SifraKatedre) { Owner = this };
                    w.ShowDialog();
                    ReapplySearchOrReload();
                }
                else
                {
                    MessageBox.Show("Please select a department to delete.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

        }

        private void DeleteCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenDeleteDialogForActiveTab();
        }

        private void DeleteCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute =
                (MainTabControl.SelectedItem == StudentiTab && StudentiDataGrid.SelectedItem != null) ||
                (MainTabControl.SelectedItem == ProfesoriTab && ProfesoriDataGrid.SelectedItem != null) ||
                (MainTabControl.SelectedItem == PredmetiTab && PredmetiDataGrid.SelectedItem != null) ||
                (MainTabControl.SelectedItem == KatedreTab && KatedreDataGrid.SelectedItem != null);
            ;
            e.Handled = true;
        }

        // File Close
        private void CloseCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }

        // Refresher after Search add-on
        private void ReapplySearchOrReload()
        {
            RefreshDaos();
            LoadData();

            var q = (SearchTextBox.Text ?? string.Empty).Trim();

            if (MainTabControl.SelectedItem == StudentiTab)
            {
                _currentQuery = q;
                RefreshStudentsGrid();
                return;
            }
            if (MainTabControl.SelectedItem == ProfesoriTab)
            {
                _currentQuery = q;
                RefreshProfesoriGrid();
                return;
            }
            if (MainTabControl.SelectedItem == PredmetiTab)
            {
                _currentQuery = q;
                RefreshPredmetiGrid();
                return;
            }
            if (MainTabControl.SelectedItem == KatedreTab)
            {
                _currentQuery = q;
                RefreshKatedreGrid();
                return;
            }

            if (!string.IsNullOrWhiteSpace(q))
                SearchButton_Click(null, new RoutedEventArgs());
        }

        // Prikaz Studenata za jednog profesora
        private void ShowProfessorStudentsButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProfesoriDataGrid.SelectedItem is Profesor prof)
            {
                var w = new ProfesorStudentiView(prof, Predmeti, Studenti);
                w.Owner = this;
                w.ShowDialog();
            }
            else
            {
                MessageBox.Show("Izaberi profesora.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Prikaz Profesora za jednog studenta
        private void ShowStudentProfessorsButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentiDataGrid.SelectedItem is Student s)
            {
                var w = new StudentProfesoriView(s, Predmeti, Profesori) { Owner = this };
                w.ShowDialog();
            }
            else
            {
                MessageBox.Show("Izaberi studenta.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Prikaz Predmet Uslov
        private void ShowSubjectConditionButton_Click(object sender, RoutedEventArgs e)
        {
            var w = new PredmetUslovView(Predmeti, Studenti) { Owner = this };
            w.ShowDialog();
        }

        // Postavljanje Sef Katedre
        private void OpenSetHeadOfDept_Click(object sender, RoutedEventArgs e)
        {
            var kdao = new KatedraDAO();
            var katedre = kdao.GetAllKatedre();
            var w = new Gui.View.PostaviSefaKatedreView(katedre, Profesori) { Owner = this };
            w.ShowDialog();
        }
    }
}
