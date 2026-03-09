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
    public partial class PredmetUslovView : Window
    {
        private readonly ObservableCollection<Predmet> _predmeti;
        private readonly ObservableCollection<Student> _studenti;
        private ListCollectionView _view;

        private enum Mode { SlusajuOba, PolozioA_NijeB, PolozioB_NijeA }

        private class Row
        {
            public string Indeks { get; set; } = "";
            public string Ime { get; set; } = "";
            public string Prezime { get; set; } = "";
            public string StatusA { get; set; } = ""; // "Sluša" / "Položio" / "Ne sluša"
            public string StatusB { get; set; } = "";
        }

        public PredmetUslovView(ObservableCollection<Predmet> predmeti,
                                ObservableCollection<Student> studenti)
        {
            InitializeComponent();
            _predmeti = predmeti;
            _studenti = studenti;

            // puni comboe
            CmbA.ItemsSource = _predmeti;
            CmbB.ItemsSource = _predmeti;
            CmbMode.SelectedIndex = 0;

            // inicijalno
            Refresh();

            // auto-osvežavanje kad se glavni prozor reloada
            Loaded += (_, __) =>
            {
                if (Owner is MainWindow mw)
                {
                    void onReload() => Dispatcher.Invoke(Refresh);
                    mw.DataReloaded += onReload;
                    Closed += (_, __) => mw.DataReloaded -= onReload;
                }
            };
        }

        private void Any_Changed(object sender, EventArgs e) => Refresh();

        private static bool Slusa(Student s, string sifra) =>
            (s.SpisakNepolozenihIspita ?? new List<Predmet>())
                .Any(p => p != null && string.Equals(p.SifraPredmeta, sifra, StringComparison.OrdinalIgnoreCase));

        private static bool Polozio(Student s, string sifra) =>
            (s.SpisakPolozenihIspita ?? new List<Ocena>())
                .Any(o => o != null && string.Equals(o.SifraPredmeta, sifra, StringComparison.OrdinalIgnoreCase));

        private static string Status(Student s, string sifra) =>
            Slusa(s, sifra) ? "Sluša"
          : Polozio(s, sifra) ? "Položio"
          : "Ne sluša";

        private Mode CurrentMode =>
            CmbMode.SelectedIndex switch
            {
                0 => Mode.SlusajuOba,
                1 => Mode.PolozioA_NijeB,
                2 => Mode.PolozioB_NijeA,
                _ => Mode.SlusajuOba
            };

        private void Refresh()
        {
            var a = CmbA.SelectedItem as Predmet;
            var b = CmbB.SelectedItem as Predmet;
            if (a == null || b == null || a.SifraPredmeta == b.SifraPredmeta)
            {
                RezultatiGrid.ItemsSource = null;
                return;
            }

            var rows = new List<Row>();
            foreach (var s in _studenti)
            {
                var sa = Status(s, a.SifraPredmeta);
                var sb = Status(s, b.SifraPredmeta);

                bool match = CurrentMode switch
                {
                    Mode.SlusajuOba => sa == "Sluša" && sb == "Sluša",
                    Mode.PolozioA_NijeB => sa == "Položio" && sb != "Položio",
                    Mode.PolozioB_NijeA => sb == "Položio" && sa != "Položio",
                    _ => false
                };
                if (!match) continue;

                rows.Add(new Row
                {
                    Indeks = s.BrojIndeksa?.ToString() ?? "",
                    Ime = s.Ime,
                    Prezime = s.Prezime,
                    StatusA = sa,
                    StatusB = sb
                });
            }

            _view = new ListCollectionView(rows);
            _view.Filter = FilterPredicate;
            RezultatiGrid.ItemsSource = _view;
        }

        private bool FilterPredicate(object o)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) return true;
            var q = Fold(SearchBox.Text);
            var r = (Row)o;
            return Fold(r.Indeks).Contains(q)
                || Fold(r.Ime).Contains(q)
                || Fold(r.Prezime).Contains(q);
        }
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
