using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EserciziQuartaDispense
{
    public abstract class Figura
    {
        protected string nome;
        protected int lato1;
        protected int lato2;

        public Figura(string nome, int lato1, int lato2)
        {
            this.nome = nome;
            this.lato1 = lato1;
            this.lato2 = lato2;
        }
        public virtual int Area()
        {
            return lato1 * lato2;
        }

    }
}
