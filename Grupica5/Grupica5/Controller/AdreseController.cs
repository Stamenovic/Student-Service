using Grupica5.Model;
using Grupica5.Storage;
using System.Collections.Generic;
using Grupica5.DAO;
using System.Linq;

public class AdreseController
{
    private AdresaDAO _adresaDAO;

    public AdreseController()
    {
        _adresaDAO = new AdresaDAO();
    }

    // Metoda za validaciju adrese
    public List<string> ValidateAdresa(Adresa adresa)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(adresa.Ulica))
            errors.Add("Ulica je obavezna.");
        if (adresa.Broj <= 0)
            errors.Add("Broj adrese mora biti pozitivan.");
        if (string.IsNullOrWhiteSpace(adresa.Grad))
            errors.Add("Grad je obavezan.");
        if (string.IsNullOrWhiteSpace(adresa.Drzava))
            errors.Add("Država je obavezna.");

        return errors;
    }

    // Prikazivanje svih adresa
    public void DisplayAdrese()
    {
        var adrese = _adresaDAO.GetAllAdrese(); // Vraća ObservableCollection<Adresa>
        foreach (var adresa in adrese)
        {
            Console.WriteLine(adresa.ToString());
        }
    }

    // Dodavanje nove adrese
    public void AddAdresa(Adresa newAdresa)
    {
        var errors = ValidateAdresa(newAdresa);
        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                Console.WriteLine(error);
            }
            return; // Stop if there are validation errors
        }

        // Dodaj novu adresu koristeći metodu DAO
        _adresaDAO.AddAdresa(newAdresa);
        Console.WriteLine("Adresa je uspešno dodata.");
    }

    // Ažuriranje postojeće adrese
    public void UpdateAdresa(Adresa oldAdresa, Adresa newAdresa)
    {
        // Dobijamo listu adresa iz ObservableCollection
        var adrese = _adresaDAO.GetAllAdrese().ToList();

        // Tražimo adresu za ažuriranje
        var adresaToUpdate = adrese.FirstOrDefault(a =>
            a.Ulica == oldAdresa.Ulica &&
            a.Broj == oldAdresa.Broj &&
            a.Grad == oldAdresa.Grad &&
            a.Drzava == oldAdresa.Drzava);

        if (adresaToUpdate != null)
        {
            // Ažuriramo polja adrese
            adresaToUpdate.Ulica = newAdresa.Ulica;
            adresaToUpdate.Broj = newAdresa.Broj;
            adresaToUpdate.Grad = newAdresa.Grad;
            adresaToUpdate.Drzava = newAdresa.Drzava;

            // Spremamo ažuriranu adresu
            _adresaDAO.SaveAdresa(adresaToUpdate);
            Console.WriteLine("Adresa je uspešno izmenjena.");
        }
        else
        {
            Console.WriteLine("Adresa nije pronađena.");
        }
    }

    // Brisanje adrese
    public void DeleteAdresa(Adresa adresaToDelete)
    {
        // Dobijamo listu adresa iz ObservableCollection
        var adrese = _adresaDAO.GetAllAdrese().ToList();

        // Tražimo adresu za brisanje
        var adresaToRemove = adrese.FirstOrDefault(a =>
            a.Ulica == adresaToDelete.Ulica &&
            a.Broj == adresaToDelete.Broj &&
            a.Grad == adresaToDelete.Grad &&
            a.Drzava == adresaToDelete.Drzava);

        if (adresaToRemove != null)
        {
            // Uklanjamo adresu
            adrese.Remove(adresaToRemove);
            _adresaDAO.SaveAdrese(adrese); // Spremamo listu adresa bez obrisane adrese
            Console.WriteLine("Adresa je uspešno obrisana.");
        }
        else
        {
            Console.WriteLine("Adresa nije pronađena.");
        }
    }
}
