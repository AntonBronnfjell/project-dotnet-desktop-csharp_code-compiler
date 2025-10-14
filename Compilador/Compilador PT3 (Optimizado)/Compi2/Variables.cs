using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compi2
{
    class Variables
    {
        public Variables(string variable, string tipo, string valor, bool uso)
        {
            Variable = variable;
            Tipo = tipo;
            Valor = valor;
            Uso = uso;
        }

        public string Variable { get; set; }
        public string Tipo { get; set; }
        public string Valor { get; set; }
        public bool Uso { get; set; }
    }
}
