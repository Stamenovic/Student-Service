using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grupica5.Serialization;

    namespace Grupica5.Model
    {
        public class StudentPredmet : ISerializable
        {
            public int StudentId { get; set; }  // ID studenta
            public int PredmetId { get; set; }  // ID predmeta

            // Konstruktor bez parametara
            public StudentPredmet() { }

            // Konstruktor sa parametrima
            public StudentPredmet(int studentId, int predmetId)
            {
                StudentId = studentId;
                PredmetId = predmetId;
            }

            // Serijalizacija u CSV
            public string[] ToCSV()
            {
                return new string[]
                {
                StudentId.ToString(),
                PredmetId.ToString()
                };
            }

            // Deserijalizacija iz CSV
            public void FromCSV(string[] values)
            {
                StudentId = int.Parse(values[0]);
                PredmetId = int.Parse(values[1]);
            }

            // Metoda za prikaz objekta u string formatu
            public override string ToString()
            {
                return $"Student ID: {StudentId}, Predmet ID: {PredmetId}";
            }
        }
    }



