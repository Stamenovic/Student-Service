using Grupica5.Console;
using Grupica5.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grupica5
{
    class Program
    {
        static void Main()
        {
            KatedraDAO katedre = new KatedraDAO();
            KatedraConsoleView KatedraView = new KatedraConsoleView(katedre);
            KatedraView.RunMenu();

            PredmetDAO predmeti = new PredmetDAO();
            PredmetConsoleView PredmetView = new PredmetConsoleView(predmeti);
            PredmetView.RunMenu();

            ProfesorDAO profesori = new ProfesorDAO();
            ProfesorConsoleView ProfesorView = new ProfesorConsoleView(profesori);
            ProfesorView.RunMenu();
        }
    }
}
