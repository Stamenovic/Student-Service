using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Grupica5.DAO;
using Grupica5.Model;

namespace GUI.View
{
    public partial class KatedraDodajPredmete : Window
    {
        private readonly Katedra _katedra;
        private readonly ObservableCollection<Predmet> _sviPredmeti;
        private readonly ObservableCollection<Profesor> _profesori;
        private readonly KatedraDAO _katedraDao = new KatedraDAO();

        private readonly ObservableCollection<Predmet> _notOnDept = new();
        private readonly ObservableCollection<Predmet> _onDept = new();

        private ListCollectionView _viewAdd;
        private ListCollectionView _viewOn;

        public KatedraDodajPredmete(
            Katedra katedra,
            ObservableCollection<Predmet> predmeti,
            ObservableCollection<Profesor> profesori)
        {
            InitializeComponent();

            _katedra = katedra ?? throw new ArgumentNullException(nameof(katedra));
            _sviPredmeti = predmeti ?? new ObservableCollection<Predmet>();
            _profesori = profesori ?? new ObservableCollection<Profesor>();

            SplitPredmeti();

            // bind + filteri
            _viewAdd = new ListCollectionView(_notOnDept);
            _viewAdd.Filter = o => FilterPredmet(o, SearchAdd.Text);
            LB_NotOnDept.ItemsSource = _viewAdd;

            _viewOn = new ListCollectionView(_onDept);
            _viewOn.Filter = o => FilterPredmet(o, SearchOn.Text);
            LB_OnDept.ItemsSource = _viewOn;
        }

        private bool FilterPredmet(object o, string q)
        {
            if (o is not Predmet p) return false;
            if (string.IsNullOrWhiteSpace(q)) return true;
            q = q.Trim().ToLowerInvariant();
            string naziv = (p.NazivPredmeta ?? "").ToLowerInvariant();
            string sifra = (p.SifraPredmeta ?? "").ToLowerInvariant();
            return naziv.Contains(q) || sifra.Contains(q);
        }

        private void SearchAdd_TextChanged(object s, TextChangedEventArgs e) => _viewAdd?.Refresh();
        private void SearchOn_TextChanged(object s, TextChangedEventArgs e) => _viewOn?.Refresh();

        private void SplitPredmeti()
        {
            _notOnDept.Clear();
            _onDept.Clear();

            var memberIds = (_katedra.Profesori ?? new List<KatedraProfesor>())
                            .Select(x => x.ProfesorId).ToHashSet();

            foreach (var pr in _sviPredmeti)
            {
                var prof = pr?.PredmetniProfesor;
                if (prof == null)
                {
                    _notOnDept.Add(pr);
                    continue;
                }

                // dopuni placeholder profesora (ako fali ime/prezime)
                if (string.IsNullOrWhiteSpace(prof.Ime) || string.IsNullOrWhiteSpace(prof.Prezime))
                {
                    var found = _profesori.FirstOrDefault(p => p.ID == prof.ID);
                    if (found != null) pr.PredmetniProfesor = found;
                }

                if (memberIds.Contains(pr.PredmetniProfesor.ID)) _onDept.Add(pr);
                else _notOnDept.Add(pr);
            }
        }

        // --- DODAJ iz taba 1 ---
        private void AddSelected_Click(object sender, RoutedEventArgs e)
        {
            var chosen = LB_NotOnDept.SelectedItems.Cast<Predmet>().ToList();
            if (chosen.Count == 0)
            {
                MessageBox.Show("Označi bar jedan predmet.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _katedra.Profesori ??= new List<KatedraProfesor>();
            var existing = _katedra.Profesori.Select(x => x.ProfesorId).ToHashSet();

            int addedProf = 0;
            foreach (var predmet in chosen)
            {
                var prof = predmet?.PredmetniProfesor;
                if (prof == null) continue;

                // dopuna profesora po ID-ju
                if (string.IsNullOrWhiteSpace(prof.Ime) || string.IsNullOrWhiteSpace(prof.Prezime))
                {
                    prof = _profesori.FirstOrDefault(p => p.ID == prof.ID) ?? prof;
                }

                if (!existing.Contains(prof.ID))
                {
                    _katedra.Profesori.Add(new KatedraProfesor(_katedra.SifraKatedre, prof.ID));
                    existing.Add(prof.ID);
                    addedProf++;
                }

                // premesti predmet iz leve u desnu listu
                _notOnDept.Remove(predmet);
                if (!_onDept.Contains(predmet)) _onDept.Add(predmet);
            }

            _katedraDao.UpdateKatedra(_katedra);
            _viewAdd.Refresh(); _viewOn.Refresh();

            MessageBox.Show(
                addedProf > 0 ? $"Dodat(o) {addedProf} profesor(a) na katedru." : "Predmeti premešteni (nema novih profesora).",
                "OK", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // --- IZBACI iz taba 2 ---
        private void RemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            var chosen = LB_OnDept.SelectedItems.Cast<Predmet>().ToList();
            if (chosen.Count == 0)
            {
                MessageBox.Show("Označi bar jedan predmet.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // ukloni predmete iz „na katedri“
            foreach (var predmet in chosen)
            {
                _onDept.Remove(predmet);
                if (!_notOnDept.Contains(predmet)) _notOnDept.Add(predmet);
            }

            // OČISTI listu profesora katedre: zadrži samo one čiji predmeti su još u _onDept
            var stillNeededProfIds = _onDept
                .Select(p => p?.PredmetniProfesor?.ID ?? -1)
                .Where(id => id >= 0)
                .ToHashSet();

            _katedra.Profesori ??= new List<KatedraProfesor>();
            _katedra.Profesori.RemoveAll(kp => !stillNeededProfIds.Contains(kp.ProfesorId));

            _katedraDao.UpdateKatedra(_katedra);
            _viewAdd.Refresh(); _viewOn.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }

    // mali helper za List<T>.RemoveAll na .NET Framework-u (ako nema)
    internal static class ListExt
    {
        public static int RemoveAll<T>(this List<T> list, Func<T, bool> predicate)
        {
            var removed = list.Where(predicate).ToList();
            foreach (var item in removed) list.Remove(item);
            return removed.Count;
        }
    }
}
