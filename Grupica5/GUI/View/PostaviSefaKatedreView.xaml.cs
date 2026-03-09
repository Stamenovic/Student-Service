using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Grupica5.DAO;
using Grupica5.Model;
using GUI;

namespace Gui.View
{
    public partial class PostaviSefaKatedreView : Window
    {
        private readonly ObservableCollection<Katedra> _katedre;
        private readonly ObservableCollection<Profesor> _profesori;
        private readonly KatedraDAO _katedraDao = new KatedraDAO();

        private ListCollectionView _view;

        public PostaviSefaKatedreView(ObservableCollection<Katedra> katedre,
                                      ObservableCollection<Profesor> profesori)
        {
            InitializeComponent();
            _katedre = katedre;
            _profesori = profesori;

            CmbKatedra.ItemsSource = _katedre;
            if (_katedre.Any()) CmbKatedra.SelectedIndex = 0;

            Loaded += (_, __) =>
            {
                if (Owner is MainWindow mw)
                {
                    void onReload() => Dispatcher.Invoke(RefreshProfGrid);
                    mw.DataReloaded += onReload;
                    Closed += (_, __) => mw.DataReloaded -= onReload;
                }
            };
        }

        private void CmbKatedra_SelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshProfGrid();
        private void Any_Refresh(object sender, EventArgs e) => _view?.Refresh();

        private void RefreshProfGrid()
        {
            var k = CmbKatedra.SelectedItem as Katedra;
            if (k == null)
            {
                ProfGrid.ItemsSource = null;
                TxtSef.Text = "";
                return;
            }

            // šef (po ID-ju) ako je u CSV-u
            var sef = _profesori.FirstOrDefault(p => p.ID == (k.SefKatedre?.ID ?? -1));
            TxtSef.Text = sef != null ? $"{sef.Ime} {sef.Prezime}" : "—";

            
            // profesori na katedri: mapiranje preko Katedra.Profesori (lista ID-jeva)
            var ids = k.Profesori?.Select(v => v.ProfesorId).ToHashSet() ?? new();
            IEnumerable<Profesor> profs;

            // ako lista postoji i nije prazna - koristi je
            if (ids.Count > 0)
            {
                profs = _profesori.Where(p => ids.Contains(p.ID));
            }
            else
            {
                // fallback: prikaži sve profesore, jer možda veze još nisu upisane u CSV
                profs = _profesori;
            }

            _view = new ListCollectionView(profs.ToList());


            
            _view.Filter = o =>
            {
                if (string.IsNullOrWhiteSpace(SearchBox.Text)) return true;
                var q = SearchBox.Text.Trim().ToLowerInvariant();
                var p = (Profesor)o;
                return (p.Ime ?? "").ToLowerInvariant().Contains(q)
                    || (p.Prezime ?? "").ToLowerInvariant().Contains(q)
                    || (p.Zvanje ?? "").ToLowerInvariant().Contains(q);
            };
            ProfGrid.ItemsSource = _view;
        }

        private bool IspunjavaUslov(Profesor p)
        {
            if (p == null) return false;
            var z = (p.Zvanje ?? "").ToLowerInvariant();

            bool dobroZvanje = z.Contains("redovni") || z.Contains("vanredni");
            int staz = p.GodineStaza > 0 ? p.GodineStaza : 0;

            return dobroZvanje && staz >= 5;
        }


        private void Postavi_Click(object sender, RoutedEventArgs e)
        {
            if (CmbKatedra.SelectedItem is not Katedra k)
            {
                MessageBox.Show("Izaberite katedru.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (ProfGrid.SelectedItem is not Profesor p)
            {
                MessageBox.Show("Izaberite profesora sa liste.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!IspunjavaUslov(p))
            {
                MessageBox.Show("Šef katedre može biti samo redovni/vanredni profesor sa najmanje 5 godina staža.",
                                "Uslov nije ispunjen", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // postavljanje i snimanje
            k.SefKatedre = p;
            _katedraDao.UpdateKatedra(k);   // snima CSV

            // UI feedback + refresh
            TxtSef.Text = $"{p.Ime} {p.Prezime}";
            MessageBox.Show("Šef katedre je uspešno postavljen.", "OK",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            // obavesti MainWindow (ako želiš odmah da se vidi svuda)
            if (Owner is MainWindow mw) mw.LoadData();
        }
    }
}
