using System.IO;
using Grupica5.Serialization;
using System.Linq;

namespace Grupica5.Storage
{
    public class Storage<T> where T : ISerializable, new()
    {
        private readonly string _fileName;
        private readonly Serializer<T> _serializer = new();

        // Konstruktor koji koristi ime fajla za serijalizaciju
        public Storage(string fileName)
        {
            _fileName = Path.Combine("../../../Data", fileName); // koristi Path.Combine za sigurno generisanje putanje
        }

        // Učitava podatke iz fajla
        public List<T> Load()
        {
            // Proveri da li direktorijum postoji
            string directoryPath = Path.GetDirectoryName(_fileName);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath); // Kreiraj direktorijum ako ne postoji
            }

            // Ukoliko fajl ne postoji, kreira ga
            if (!File.Exists(_fileName))
            {
                try
                {
                    using (FileStream fs = File.Create(_fileName)) { } // Otvara fajl za kreiranje
                }
                catch (Exception ex)
                {
                    throw new IOException($"Ne može se kreirati fajl: {_fileName}", ex);
                }
            }

            // Čita linije iz fajla
            IEnumerable<string> lines = File.ReadLines(_fileName);
            List<T> objects = _serializer.FromCSV(lines.ToList());

            return objects ?? new List<T>(); // Ako je rezultat null, vrati praznu listu
        }

        // Čuva podatke u fajl
        public void Save(List<T> objects)
        {
            // Serijalizuje objekat u CSV format
            string serializedObjects = _serializer.ToCSV(objects);

            try
            {
                // Piše u fajl
                using (StreamWriter streamWriter = new StreamWriter(_fileName))
                {
                    streamWriter.Write(serializedObjects);
                }
            }
            catch (IOException ex)
            {
                throw new IOException($"Greška prilikom pisanja u fajl: {_fileName}", ex);
            }
        }
    }
}
