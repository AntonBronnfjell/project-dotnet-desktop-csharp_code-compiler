using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compi2
{
    class Variables
    {
        public Variables(string variable, string tipo, string valor)
        {
            Variable = variable;
            Tipo = tipo;
            Valor = valor;
        }

        public string Variable { get; set; }
        public string Tipo { get; set; }
        public string Valor { get; set; }
    }
}
