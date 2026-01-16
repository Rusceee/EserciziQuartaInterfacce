using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EserciziQuartaDispense
{
    internal class Rettangolo : Figura, Interfacce.IForma
    {
        public Rettangolo(string nome, int lato1, int lato2) : base(nome, lato1, lato2)
        {
        }
        public string forma()
        {
            return "Rettangolo";
        }
    }
    
    }

