using Grupica5.Model;
using Grupica5.Storage;
using System.Collections.ObjectModel;
using System.Linq;

namespace Grupica5.DAO
{
    public class AdresaDAO
    {
        private readonly ObservableCollection<Adresa> _adrese;  // Koristimo ObservableCollection
        private readonly Storage<Adresa> _storage;

        // Konstruktor za inicijalizaciju Storage-a i učitavanje podataka
        public AdresaDAO()
        {
            _storage = new Storage<Adresa>("adrese.csv");
            _adrese = new ObservableCollection<Adresa>(_storage.Load());  // Učitavamo podatke u ObservableCollection
            _adrese.CollectionChanged += Adrese_CollectionChanged;  // Dodajemo event handler za promene u kolekciji
        }

        // Handler koji se poziva kada dođe do promene u kolekciji
        private void Adrese_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Ovaj metod može biti korišćen za obavestiti posmatrače ili osvežiti UI
            // Ako koristite Observer pattern, pozovite NotifyObservers ovde
            // NotifyObservers();
        }

        // Dodaj novu Adresu
        public Adresa AddAdresa(Adresa adresa)
        {
            var existingAdresa = _adrese.FirstOrDefault(a =>
                a.Ulica == adresa.Ulica &&
                a.Broj == adresa.Broj &&
                a.Grad == adresa.Grad &&
                a.Drzava == adresa.Drzava
            );

            if (existingAdresa != null)
            {
                return existingAdresa; // Ako već postoji, vrati postojeću adresu
            }

            _adrese.Add(adresa);
            _storage.Save(_adrese.ToList());
            return adresa;
        }


        // Ažuriraj postojeću Adresu
        public Adresa? UpdateAdresa(Adresa adresa)
        {
            // Pronađi staru adresu prema studentu — pretpostavimo da se nalazi po ulici (ili dodaj ID ako postoji)
            var staraAdresa = _adrese.FirstOrDefault(a =>
                a.Ulica == adresa.Ulica || a.Grad == adresa.Grad || a.Drzava == adresa.Drzava
            );

            if (staraAdresa != null)
            {
                _adrese.Remove(staraAdresa); // Ukloni staru adresu
            }

            _adrese.Add(adresa); // Dodaj novu verziju
            _storage.Save(_adrese.ToList()); // Snimi sve adrese

            return adresa;
        }


        // Ukloni Adresu prema njenim detaljima
        public Adresa? RemoveAdresa(Adresa adresa)
        {
            if (adresa == null) return null;

            var adresaZaBrisanje = _adrese.FirstOrDefault(a =>
                a.Ulica == adresa.Ulica &&
                a.Broj == adresa.Broj &&
                a.Grad == adresa.Grad &&
                a.Drzava == adresa.Drzava);

            if (adresaZaBrisanje != null)
            {
                _adrese.Remove(adresaZaBrisanje);
                _storage.Save(_adrese.ToList());
                return adresaZaBrisanje;
            }

            return null;
        }


        // Vratiti sve Adrese
        public ObservableCollection<Adresa> GetAllAdrese()
        {
            return _adrese;
        }

        // Snimiti jednu Adresu
        public void SaveAdresa(Adresa adresa)
        {
            _adrese.Add(adresa);  // Dodajemo Adresu u kolekciju
            _storage.Save(_adrese.ToList());  // Snimanje promena u storage
        }

        // Snimiti sve Adrese
        public void SaveAdrese(List<Adresa> adrese)
        {
            _storage.Save(adrese);  // Snimanje liste Adresa u storage
        }

        // Učitaj jednu Adresu na osnovu Ulice
        public Adresa? LoadAdresa(string ulica)
        {
            var adresa = _adrese.FirstOrDefault(a => a.Ulica == ulica);
            return adresa;
        }
    }
}
