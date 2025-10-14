using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Compi2
{
    class Semantico
    {
        public List<Variables> variables = new List<Variables>();
        public List<string> postfijo = new List<string>();
        public int temporales = 0;

        public void AnalizarSemantico(List<Token> tokens, List<Token> errores)
        {
            TablaDeVariables(tokens, errores);
            RevisarVariables(tokens, variables, errores);
            if (errores.Count == 0)
                CrearPostfijo(tokens);
        }

        private void TablaDeVariables(List<Token> tokens, List<Token> errores)
        {
            Token item;
            bool creada = false;
            for (int i = 0; i < tokens.Count; i++)
            {
                item = tokens[i];
                switch (item.Index)
                {
                    case 200:
                        variables.Add(new Variables(tokens[i + 1].Lexema, "metodo", "metodo", true));
                        creada = true;
                        break;
                    case 210:
                        variables.Add(new Variables(tokens[i + 1].Lexema, "entero", "0", false));
                        creada = true;
                        break;
                    case 211:
                        variables.Add(new Variables(tokens[i + 1].Lexema, "decimal", "0", false));
                        creada = true;
                        break;
                    case 212:
                        variables.Add(new Variables(tokens[i + 1].Lexema, "string", "''", false));
                        creada = true;
                        break;
                    default:
                        creada = false;
                        break;
                }
                if (creada == true)
                {
                    i += 2;
                    if (variables.Where(existe => existe.Variable == tokens[i - 1].Lexema).Count() > 1)
                    {
                        if (item.Index == 200)
                            errores.Add(new Token("Error", "El metodo " + tokens[i - 1].Lexema + " ya se encuestra declarado", 312, item.Linea));
                        else
                            errores.Add(new Token("Error", "La variable " + tokens[i - 1].Lexema + " ya se encuentra declarada", 313, item.Linea));
                        variables.RemoveAt(variables.Count - 1);
                    }
                }
            }
        }

        private void RevisarVariables(List<Token> tokens, List<Variables> tabla, List<Token> errores)
        {
            string bandera = string.Empty;
            Token item;
            Variables var;
            for (int i = 0; i < tokens.Count; i++)
            {
                item = tokens[i];
                if (item.Index == 202 || item.Index == 225 || item.Index == 252 || item.Index == 253)
                    bandera = string.Empty;
                else if ((item.Index >= 210 && item.Index == 212) || item.Index == 200)
                    i += 2;
                else if (item.Index == 263)
                {
                    var = (from vr in tabla where vr.Variable == item.Lexema select vr).FirstOrDefault();
                    if (var == null)
                        errores.Add(new Token("Error", "La variable " + item.Lexema + " no está declarada", 300, item.Linea));
                    else if (string.IsNullOrEmpty(bandera))
                        bandera = var.Tipo;
                    else if (VerificarCompatibilidad(var.Tipo, bandera))
                        errores.Add(new Token("Error", "Incompatibilidad de tipos: dato " + bandera + " no acepta" + var.Tipo, 301, item.Linea));
                }
                //"entero"
                else if (item.Index == 261 && bandera == "entero")
                    errores.Add(new Token("Error", "Incompatibilidad de tipos: los enteros no aceptan decimales", 302, item.Linea));
                //"entero"
                else if (item.Index == 260 && (bandera == "int" || bandera == "decimal"))
                    errores.Add(new Token("Error", "Incompatibilidad de tipos: dato " + bandera + " no acepta cadenas", 303, item.Linea));
                //"cadena"
                else if ((item.Index == 261 || item.Index == 262) && bandera == "string")
                    errores.Add(new Token("Error", "Incompatibilidad de tipos: dato " + bandera + " no acepta numeros", 304, item.Linea));
                //"entero" || "decimal" || "cadena"
                else if ((item.Index == 263 || item.Index == 0) && (bandera == "int" || bandera == "decimal" || bandera == "string"))
                    errores.Add(new Token("Error", "Intento de usar metodo como variable", 305, item.Linea));
                else if (item.Index == 230) //call
                {
                    var = (from vr in tabla where vr.Variable == tokens[i + 1].Lexema select vr).FirstOrDefault();
                    if (var == null)
                        errores.Add(new Token("Error", "Metodo " + tokens[i + 1].Lexema + " inexistente", 306, item.Linea));
                    else if (var.Tipo != "metodo")
                        errores.Add(new Token("Error", "Incompatibilidad de tipos: el identificador " + var.Variable + " es un metodo" + var.Tipo, 307, item.Linea));
                    i += 3;
                }
                else if (item.Index == 231) //read
                {
                    var = (from vr in tabla where vr.Variable == tokens[i + 1].Lexema select vr).FirstOrDefault();
                    if (var == null)
                        errores.Add(new Token("Error", "Variable " + item.Lexema + " no declarada", 308, item.Linea));
                    i += 3;
                }
                else if (item.Index == 232) //write
                {
                    if (tokens[i + 1].Index != 260)
                    {
                        var = (from vr in tabla where vr.Variable == tokens[i + 1].Lexema select vr).FirstOrDefault();
                        if (var == null)
                            errores.Add(new Token("Error", "Variable " + tokens[i + 1].Lexema + " no declarada", 309, item.Linea));
                    }
                    i += 3;
                }
                //"cadena"
                else if ((item.Index == 223 || item.Index == 224) && bandera == "string") // ( )
                    errores.Add(new Token("Error", "Una cadena no acepta " + item.Lexema, 310, item.Linea));
                else if ((item.Index >= 240 && item.Index <= 251) && VerificarCompatibilidad(item.Lexema, bandera)) //
                    errores.Add(new Token("Error", "El operador " + item.Lexema + " no compatible con tipo de dato" + bandera, 311, item.Linea));
                //Checar si la variable se usó
                if (i > 0 && tokens[i - 1].Lexema != "int" && tokens[i - 1].Lexema != "decimal" && tokens[i - 1].Lexema != "string")
                    if (tabla.Exists(vars => vars.Variable == item.Lexema) == true)
                        tabla.Find(vars => vars.Variable == item.Lexema).Uso = true;

            }
        }

        private void CrearPostfijo(List<Token> tokens)
        {
            List<string> pila = new List<string>();
            Token item;
            int temporalesAux = 0, contSi = 0, contMientras = 0, contMetodo = 0;
            bool condicion = false;
            string mensaje, num;

            for (int i = 0; i < tokens.Count; i++)
            {
                item = tokens[i];
                if(item.Index >= 210 && item.Index <= 212) //Tipos de datos
                    i += 2;
                else if((item.Index >= 260 && item.Index <= 263) || item.Index == 201) //Igualaciones
                    postfijo.Add(item.Lexema);
                else if (item.Index >= 230 && item.Index <= 232) //Call, Write y Read; podría quitar el igual
                {
                    postfijo.Add(item.Lexema);
                    postfijo.Add(tokens[i + 1].Lexema);
                    i += 2;
                }
                else if (item.Lexema == "=") //igual
                { 
                    if (temporalesAux > temporales)
                        temporales = temporalesAux;
                    temporalesAux = 0;
                    SimboloAritmetico(postfijo, pila, item.Lexema);
                }
                else if (item.Index >= 241 && item.Index <= 253) //operadores
                {
                    if (!condicion)
                        temporalesAux++;
                    SimboloAritmetico(postfijo, pila, item.Lexema);
                }
                else if (item.Index == 225) //punto y coma
                {
                    while (pila.Count - 1 > -1 && pila[pila.Count - 1] != "=")
                    {
                        postfijo.Add(pila[pila.Count - 1]);
                        pila.RemoveAt(pila.Count - 1);
                    }
                    postfijo.Add(pila[pila.Count - 1]);
                    pila.RemoveAt(pila.Count - 1);
                }
                else if (item.Index == 220) //if
                {
                    condicion = true;
                    contSi++;
                    mensaje = item.Lexema + contSi;
                    pila.Add(mensaje);
                    postfijo.Add(mensaje);
                }
                else if (item.Index == 221) //else
                {
                    num = pila[pila.Count - 1].Substring(2);
                    pila.RemoveAt(pila.Count - 1);
                    mensaje = "else" + num;
                    pila.Add(mensaje);
                    postfijo.Add(mensaje);
                }
                else if (item.Index == 222) //while
                {
                    condicion = true;
                    contMientras++;
                    mensaje = item.Lexema + contMientras;
                    pila.Add(mensaje);
                    postfijo.Add(mensaje);
                }
                else if (item.Index == 200) //void
                {
                    contMetodo++;
                    mensaje = item.Lexema + contMetodo;
                    pila.Add(mensaje);
                    postfijo.Add(mensaje);
                }
                else if (item.Index == 223) //(
                    pila.Add(item.Lexema);
                else if (item.Index == 224) //)
                {
                    while (pila.Count - 1 > -1 && pila[pila.Count - 1] != "(")
                    {
                        postfijo.Add(pila[pila.Count - 1]);
                        pila.RemoveAt(pila.Count - 1);
                    }
                    pila.RemoveAt(pila.Count - 1);
                }
                else if (item.Index == 202) //{
                {
                    condicion = false;
                    mensaje = "i_" + pila[pila.Count - 1];
                    postfijo.Add(mensaje);
                }
                //si
                else if (i + 1 < tokens.Count && item.Index == 203 && Regex.IsMatch(pila[pila.Count - 1], @"^if[0-9]+$") && tokens[i + 1].Index != 221)//caso especial del fin de si
                {
                    mensaje = "f_" + pila[pila.Count - 1];
                    postfijo.Add(mensaje);
                    num = mensaje.Substring(4);
                    postfijo.Add("else" + num);
                    postfijo.Add("i_else" + num);
                    postfijo.Add("f_else" + num);
                    pila.RemoveAt(pila.Count - 1);
                }
                else if (item.Index == 203) //}
                {
                    mensaje = "f_" + pila[pila.Count - 1];
                    postfijo.Add(mensaje);
                    if (!Regex.IsMatch(mensaje, @"^f_if[0-9]+$"))
                        pila.RemoveAt(pila.Count - 1);
                }
            }
            if (temporalesAux > temporales)
                temporales = temporalesAux;

            Folding();
        }

        private void SimboloAritmetico(List<string> lista, List<string> pila, string operador)
        {
            if (pila.Count == 0)
                pila.Add(operador);
            else
            {
                //aquí se maneja la jerarquía de los símbolos
                int operadorActual = JerarquiaOperadores(operador), valorOperadorInicioPila = JerarquiaOperadores(pila[pila.Count - 1]), i = pila.Count - 1;
                while ((pila[pila.Count - 1] == "*" || pila[pila.Count - 1] == "/" || pila[pila.Count - 1] != "+" || pila[pila.Count - 1] == "-" ||
                    pila[pila.Count - 1] == "=" || pila[pila.Count - 1] == "<" || pila[pila.Count - 1] != ">" || pila[pila.Count - 1] == "<=" ||
                    pila[pila.Count - 1] == ">=" || pila[pila.Count - 1] == "==" || pila[pila.Count - 1] != "!=" || pila[pila.Count - 1] != "&&" || pila[pila.Count - 1] != "||")
                    && operadorActual <= valorOperadorInicioPila)
                {
                    lista.Add(pila[i]);
                    pila.RemoveAt(i);
                    i--;
                    valorOperadorInicioPila = JerarquiaOperadores(pila[i]);
                }
                pila.Add(operador);
            }
        }        

        private bool VerificarCompatibilidad(string dato, string bandera)
        {
            bool compatible = true;
            switch (bandera)
            {
                //"entero"
                case "entero":
                    if (dato == "entero" || dato == "+" || dato == "-" || dato == "*" || dato == "=" || dato == "<" || dato == ">" || dato == "<=" || dato == ">=" || dato == "==" || dato == "!=")
                        compatible = false;
                    break;
                case "decimal":
                    //dato == "entero"
                    if (dato == "decimal" || dato == "int" || dato == "+" || dato == "-" || dato == "*" || dato == "/" || dato == "=" || dato == "<" || dato == ">" || dato == "<=" || dato == ">=" || dato == "==" || dato == "!=")
                        compatible = false;
                    break;
                //"Cadena"
                case "string":
                    if (dato == "string" || dato == "=" || dato == "+" || dato == "==" || dato == "!=")
                        compatible = false;
                    break;
                case "metodo":
                    if (dato == "metodo")
                        compatible = false;
                    break;
            }
            return compatible;
        }

        private int JerarquiaOperadores(string operador)
        {
            if (operador == "||")
                return 1;
            else if (operador == "&&")
                return 2;
            else if (operador == "=" || operador == "<" || operador == ">" || operador == "<=" || operador == ">=" || operador == "==" || operador == "!=")
                return 3;
            else if (operador == "+" || operador == "-")
                return 4;
            else if (operador == "*" || operador == "/")
                return 5;
            return 0;
        }

        private void Folding()
        {
            bool encontrado = true;
            while (encontrado == true)
            {
                encontrado = false;
                for (int i = postfijo.Count - 1; i > -1; i--)
                {
                    if (postfijo[i] == "-" || postfijo[i] == "+" || postfijo[i] == "/" || postfijo[i] == "*")
                    {
                        if (Constantes(postfijo[i - 1]) == true && Constantes(postfijo[i - 2]) == true)
                        {
                            postfijo[i - 2] = Operar(postfijo[i], postfijo[i - 2], postfijo[i - 1]);
                            postfijo.RemoveAt(i);
                            postfijo.RemoveAt(i - 1);
                            i -= 2;
                            encontrado = true;
                        }
                    }
                }
            }
        }

        private bool Constantes(string dato)
        {
            for (int i = 0; i < dato.Length; i++)
            {
                if (dato[i] != '.' && Char.IsDigit(dato[i]) == false)
                    return false;
            }
            return true;
        }

        private string Operar(string operador, string constante1, string constante2)
        {
            if(operador == "*")
                return (Convert.ToDecimal(constante1) * Convert.ToDecimal(constante2)).ToString();
            else if(operador == "-")
                return (Convert.ToDecimal(constante1) - Convert.ToDecimal(constante2)).ToString();
            else if (operador == "+")
                return (Convert.ToDecimal(constante1) + Convert.ToDecimal(constante2)).ToString();
            else if (operador == "/")
                return (Convert.ToDecimal(constante1) / Convert.ToDecimal(constante2)).ToString();
            return "";
        }
    }
}
