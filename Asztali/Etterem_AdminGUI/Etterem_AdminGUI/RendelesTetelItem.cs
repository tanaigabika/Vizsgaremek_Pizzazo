using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Etterem_AdminGUI
{
    public class RendelesTetelItem
    {
        public int TermekId { get; set; }
        public string TermekNev { get; set; }
        public string TermekTipus { get; set; }
        public int? MeretId { get; set; }
        public string MeretNev { get; set; }
        public int EgysegAr { get; set; }
        public int Mennyiseg { get; set; }
        public string ExtraFeltet { get; set; }
        public int Osszeg
        {
            get { return EgysegAr * Mennyiseg; }
        }
    }
}