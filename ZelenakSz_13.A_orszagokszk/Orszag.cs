using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZelenakSz_13.A_orszagokszk
{
    public class Orszag
    {
        public string Nev { get; set; }
        public double Nepesseg { get; set; }
        public string Kontinens { get; set; }
        public override string ToString() => $"{Nev} ({Nepesseg} ezer fő)";
    }
}
