using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Etterem_AdminGUI
{
    public class MeretItem
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public int Ar { get; set; }

        public override string ToString()
        {
            return Nev + " - " + Ar + " Ft";
        }
    }
}