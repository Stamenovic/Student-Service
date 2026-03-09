using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grupica5.Serialization;

namespace Grupica5.Model
{
    public class KatedraProfesor : ISerializable
    {
        public string SifraKatedre { get; set; }
        public int ProfesorId { get; set; }

        public KatedraProfesor() { }

        public KatedraProfesor(string sifraKatedre, int profesorId)
        {
            SifraKatedre = sifraKatedre;
            ProfesorId = profesorId;
        }

        public string[] ToCSV()
        {
            return new string[] { SifraKatedre, ProfesorId.ToString() };
        }

        public void FromCSV(string[] values)
        {
            SifraKatedre = values[0];
            ProfesorId = int.Parse(values[1]);
        }

        public override string ToString()
        {
            return $"Katedra Sifra: {SifraKatedre}, Profesor ID: {ProfesorId}";
        }
    }

}
