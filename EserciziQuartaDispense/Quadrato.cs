using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EserciziQuartaDispense
{
    public class Quadrato : Figura, Interfacce.IForma
    {
        public Quadrato(string nome, int lato) : base(nome, lato, lato)
        {
        }
        public string forma()
        {
            return "Quadrato";
        }
    }
}
