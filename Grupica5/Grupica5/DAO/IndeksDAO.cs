using Grupica5.Model;
using Grupica5.Serialization;
using Grupica5.Storage;
using System.Collections.ObjectModel;
using System.Linq;

namespace Grupica5.DAO
{
    public class IndeksDAO
    {
        private readonly ObservableCollection<Indeks> _indeksi;
        private readonly Storage<Indeks> _storage;

        // Konstruktor za inicijalizaciju Storage-a i učitavanje podataka
        public IndeksDAO()
        {
            _storage = new Storage<Indeks>("indeksi.csv");
            _indeksi = new ObservableCollection<Indeks>(_storage.Load());
            _indeksi.CollectionChanged += Indeksi_CollectionChanged;
        }

        // Handler koji se poziva kada dođe do promene u kolekciji
        private void Indeksi_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
        }

        // Dodaj novi Indeks
        public Indeks AddIndeks(Indeks indeks)
        {
            var existingIndeks = _indeksi.FirstOrDefault(i =>
                i.OznakaSmera == indeks.OznakaSmera &&
                i.BrojUpisa == indeks.BrojUpisa &&
                i.GodinaUpisa == indeks.GodinaUpisa
            );

            if (existingIndeks != null)
            {
                // Ako indeks već postoji, ne dodaj ga ponovo
                return existingIndeks;
            }

            _indeksi.Add(indeks);
            _storage.Save(_indeksi.ToList());
            return indeks;
        }


        // Ažuriraj postojeći Indeks
        public Indeks? UpdateIndeks(Indeks indeks)
        {
            Indeks? oldIndeks = _indeksi.FirstOrDefault(i =>
                i.OznakaSmera == indeks.OznakaSmera &&
                i.BrojUpisa == indeks.BrojUpisa &&
                i.GodinaUpisa == indeks.GodinaUpisa
            );

            if (oldIndeks == null) return null;

            // Ažuriranje podataka o indeksu
            oldIndeks.BrojUpisa = indeks.BrojUpisa;
            oldIndeks.OznakaSmera = indeks.OznakaSmera;
            oldIndeks.GodinaUpisa = indeks.GodinaUpisa;

            // Snimanje promena
            _storage.Save(_indeksi.ToList());
            return oldIndeks;
        }

        // Ukloni Indeks prema njegovim detaljima
        public Indeks? RemoveIndeks(Indeks indeks)
        {
            if (indeks == null) return null;

            var indeksZaBrisanje = _indeksi.FirstOrDefault(i =>
                i.OznakaSmera == indeks.OznakaSmera &&
                i.BrojUpisa == indeks.BrojUpisa &&
                i.GodinaUpisa == indeks.GodinaUpisa);

            if (indeksZaBrisanje != null)
            {
                _indeksi.Remove(indeksZaBrisanje);
                _storage.Save(_indeksi.ToList());
                return indeksZaBrisanje;
            }

            return null;
        }



        // Vratiti sve Indekse
        public ObservableCollection<Indeks> GetAllIndeksi()
        {
            return _indeksi;
        }
    }
}
