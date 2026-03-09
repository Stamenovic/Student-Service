using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Grupica5.Model;
using GUI;

namespace Gui.View
{
    public partial class StudentProfesoriView : Window
    {
        private readonly Student _student;
        private readonly ObservableCollection<Predmet> _predmeti;
        private readonly ObservableCollection<Profesor> _profesori;
        private ListCollectionView _view;

        public string Naslov { get; set; }

        private class ProfRow
        {
            public int ProfesorID { get; set; }
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string PredmetiNazivi { get; set; } = "";
            public string PredmetiToolTip { get; set; } = "";
        }

        public StudentProfesoriView(Student student,
                                    ObservableCollection<Predmet> predmeti,
                                    ObservableCollection<Profesor> profesori)
        {
            InitializeComponent();
            _student = student;
            _predmeti = predmeti;
            _profesori = profesori;

            Naslov = $"Profesori kod studenta: {student.Ime} {student.Prezime} ({student.BrojIndeksa})";
            DataContext = this;

            // inicijalno punjenje
            RefreshGrid();

            // reakcije na promene
            _predmeti.CollectionChanged += (_, __) => RefreshGrid();
            _profesori.CollectionChanged += (_, __) => RefreshGrid();
            Activated += (_, __) => RefreshGrid();

            // poveži se na globalni reload kada se prozor učita (Owner je tada postavljen)
            Loaded += (_, __) =>
            {
                if (Owner is MainWindow mw)
                {
                    void onReload() => Dispatcher.Invoke(RefreshGrid);
                    mw.DataReloaded += onReload;
                    Closed += (_, __) => mw.DataReloaded -= onReload;
                }
            };
        }

        private void RefreshGrid()
        {
            // UZIMAMO SAMO NEPOLOŽENE KOD OVOG STUDENTA
            var nepolozeni = (_student.SpisakNepolozenihIspita ?? new List<Predmet>())
                             .Where(p => p?.PredmetniProfesor != null);

            // Grupisanje po profesoru
            var rows = nepolozeni
                .GroupBy(p => p.PredmetniProfesor.ID)
                .Select(g =>
                {
                    // Uzmi podatke o profesoru (iz kolekcije ili sa prvog predmeta)
                    var prof = _profesori.FirstOrDefault(x => x.ID == g.Key) ?? g.First().PredmetniProfesor;

                    var nazivi = string.Join(", ", g.Select(p => p.NazivPredmeta).Distinct());
                    var tooltip = string.Join("; ", g.Select(p => $"{p.SifraPredmeta} – {p.NazivPredmeta}").Distinct());

                    return new ProfRow
                    {
                        ProfesorID = g.Key,
                        Ime = prof?.Ime ?? "",
                        Prezime = prof?.Prezime ?? "",
                        PredmetiNazivi = nazivi,
                        PredmetiToolTip = tooltip
                    };
                })
                .OrderBy(r => r.Prezime)
                .ThenBy(r => r.Ime)
                .ToList();

            _view = new ListCollectionView(rows);
            _view.Filter = FilterPredicate;
            ProfesoriGrid.ItemsSource = _view;
        }

        private bool FilterPredicate(object o)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) return true;
            var q = Fold(SearchBox.Text);
            var r = (ProfRow)o;
            return Fold(r.Ime).Contains(q)
                || Fold(r.Prezime).Contains(q)
                || Fold(r.PredmetiNazivi).Contains(q);
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => _view?.Refresh();

        // helper za case/diacritic-insensitive
        private static string Fold(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            s = s.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (var ch in s)
            {
                var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToLowerInvariant(ch));
            }
            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }
    }
}
