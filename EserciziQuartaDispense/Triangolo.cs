using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EserciziQuartaDispense
{
    internal class Triangolo : Figura, Interfacce.IForma
    {
       
        public Triangolo(string nome, int lato1, int lato2) : base(nome, lato1, lato2)
        {
           
        }
        public override int Area()
        {

            return ( lato1 * lato2 )/ 2;
        }
        public string forma()
        {
            return "Triangolo";
        }
}
    
}
