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
    public partial class ProfesorStudentiView : Window
    {
        private readonly Profesor _prof;
        private readonly ObservableCollection<Predmet> _predmeti;
        private readonly ObservableCollection<Student> _studenti;

        private ListCollectionView _view;

        public string Naslov { get; set; }

        // DTO samo za prikaz
        private class StudentRow
        {
            public string BrojIndeksa { get; set; } = "";
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string PredmetiNazivi { get; set; } = "";   // npr. "Matematika, Analiza 1"
            public string PredmetiToolTip { get; set; } = "";  // npr. "P1 – Matematika; P2 – Analiza 1"
            public int ID { get; set; }
        }

        public ProfesorStudentiView(Profesor prof,
                                    ObservableCollection<Predmet> predmeti,
                                    ObservableCollection<Student> studenti)
        {
            InitializeComponent();
            _prof = prof;
            _predmeti = predmeti;
            _studenti = studenti;

            // inicijalno punjenje — odmah na otvaranju
            RefreshGrid();

            // reaguj na promene kolekcija u runtime-u
            _predmeti.CollectionChanged += (_, __) => RefreshGrid();
            _studenti.CollectionChanged += (_, __) => RefreshGrid();
            Activated += (_, __) => RefreshGrid();

            // reaguj na globalni reload iz MainWindow (posle LoadData)
            if (Owner is MainWindow mw)
            {
                void onReload() => Dispatcher.Invoke(RefreshGrid);
                mw.DataReloaded += onReload;
                Closed += (_, __) => mw.DataReloaded -= onReload; // odjava
            }
        }


        private void RefreshGrid()
        {
            var profId = _prof.ID;

            var sifrePredmetaProfesora = _predmeti
                .Where(p => p?.PredmetniProfesor != null && p.PredmetniProfesor.ID == profId)
                .Select(p => p.SifraPredmeta)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var rows = new List<StudentRow>();

            if (sifrePredmetaProfesora.Count > 0)
            {
                foreach (var s in _studenti)
                {
                    // uzmi sve NEPOLOŽENE predmete tog studenta koji pripadaju ovom profesoru
                    var nepolozeniKodProf = (s.SpisakNepolozenihIspita ?? new List<Predmet>())
                        .Where(pr => pr != null && sifrePredmetaProfesora.Contains(pr.SifraPredmeta))
                        .ToList();

                    if (nepolozeniKodProf.Count > 0)
                    {
                        var nazivi = string.Join(", ", nepolozeniKodProf.Select(p => p.NazivPredmeta).Distinct());
                        var tooltip = string.Join("; ", nepolozeniKodProf
                                                    .Select(p => $"{p.SifraPredmeta} – {p.NazivPredmeta}")
                                                    .Distinct());

                        rows.Add(new StudentRow
                        {
                            ID = s.ID,
                            BrojIndeksa = s.BrojIndeksa?.ToString() ?? "",
                            Ime = s.Ime,
                            Prezime = s.Prezime,
                            PredmetiNazivi = nazivi,
                            PredmetiToolTip = tooltip
                        });
                    }
                }
            }

            _view = new ListCollectionView(rows);
            _view.Filter = FilterPredicate;
            StudentiGrid.ItemsSource = _view;
        }




        private bool FilterPredicate(object o)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) return true;
            var q = SearchBox.Text.Trim();
            var r = (StudentRow)o;

            // jednostavna pretraga po indeksu, imenu, prezimenu
            return ContainsLike(r.BrojIndeksa, q)
                || ContainsLike(r.Ime, q)
                || ContainsLike(r.Prezime, q)
                || ContainsLike(r.PredmetiNazivi, q);
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _view?.Refresh();
        }

        // ===== helpers (case-insensitive + accent-insensitive) isto kao u MainWindow =====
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
        private static bool ContainsLike(string hay, string needle) => Fold(hay).Contains(Fold(needle));

        private static IEnumerable<string> SifreKodStudenta(Student s)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (s.SpisakPolozenihIspita != null)
                foreach (var o in s.SpisakPolozenihIspita)
                    if (!string.IsNullOrWhiteSpace(o?.SifraPredmeta))
                        set.Add(o.SifraPredmeta);

            if (s.SpisakNepolozenihIspita != null)
                foreach (var pr in s.SpisakNepolozenihIspita)
                    if (!string.IsNullOrWhiteSpace(pr?.SifraPredmeta))
                        set.Add(pr.SifraPredmeta);

            return set;
        }

        private static IEnumerable<string> NepolozeniSifreKodStudenta(Student s)
        {
            return (s.SpisakNepolozenihIspita ?? new List<Predmet>())
                .Select(pr => pr?.SifraPredmeta)
                .Where(sf => !string.IsNullOrWhiteSpace(sf))
                .Distinct(StringComparer.OrdinalIgnoreCase);
        }




    }
}
