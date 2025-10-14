using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Compi2
{
    class Lexico
    {
        Sintactico Sintactico = new Sintactico();
        public List<Token> tokens = new List<Token>(), errores = new List<Token>(), posibleError = new List<Token>();

        public void AnalisisLexico(string codigo)
        {
            string[] Lineas = codigo.Split('\n');
            string linea, expresion;
            int llaves = 0;

            for (int lineas = 0; lineas < Lineas.Length; lineas++)
            {
                linea = Lineas[lineas];
                if (!string.IsNullOrEmpty(linea))
                {
                    expresion = RevisarLinea(linea);
                    if (string.IsNullOrEmpty(expresion))
                        errores.Add(new Token("Error", "La sentencia no se detecto: " + linea, 100, lineas + 1));
                    else
                    {
                        switch (expresion)
                        {
                            case "RA":
                            case "while":
                            case "if":
                                Parentesis(linea, errores, lineas + 1);
                                Sintactico.SepararLinea(linea, lineas + 1, tokens);
                                break;
                            case "else":
                            case "void":
                                Sintactico.SepararLinea(linea, lineas + 1, tokens);
                                break;
                            case "cierre":
                                llaves--;
                                if(posibleError.Count > 0)
                                    posibleError.RemoveAt(posibleError.Count - 1);
                                Sintactico.SepararLinea(linea, lineas + 1, tokens);
                                break;
                            case "abre":
                                llaves++;
                                posibleError.Add(new Token("Error", expresion, 1000, lineas + 1));
                                Sintactico.SepararLinea(linea, lineas + 1, tokens);
                                break;
                            default:
                                Sintactico.SepararLinea(linea, lineas + 1, tokens);
                                break;
                        }
                    }
                }
            }
            if (llaves > 0)
                errores.Add(new Token("Error", "Llave sin cerrar", 101, posibleError[posibleError.Count - 1].Linea));
            else if (llaves < 0)
                errores.Add(new Token("Error", "No se abrio la llave", 102, 0));
            if (tokens.Exists(tk => tk.Index == 201) == false)
                errores.Add(new Token("Error", "Falta el Main", 103, 0));
        }

        public string RevisarLinea(string linea)
        {
            if (linea == "}")
                return "cierre";
            else if (linea == "{")
                return "abre";
            else if (Regex.IsMatch(linea, @"^int\s+[A-Za-z]+[0-9]*\s*;$"))
                return "int";
            //else if (Regex.IsMatch(linea, @"^int\s+[A-Za-z]+[0-9]*\s*=(\s*(\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*(\s\))*)*(\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)(\s*\))*\s*;$"))
            //    return "int";
            else if (Regex.IsMatch(linea, @"^decimal\s+[A-Za-z]+[0-9]*\s*;$"))
                return "decimal";
            //else if (Regex.IsMatch(linea, @"^decimal\s+[A-Za-z]+[0-9]*\s*=(\s*(\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*(\s\))*)*(\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)(\s*\))*\s*;$"))
            //    return "decimal";
            else if (Regex.IsMatch(linea, @"^string\s+[A-Za-z]+[0-9]*\s*;$"))
                return "string";
            //else if (Regex.IsMatch(linea, @"^string\s+[A-Za-z]+[0-9]*\s*=\s*(([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')\s*;$"))
            //    return "string";
            else if (Regex.IsMatch(linea, @"^[A-Za-z]+[0-9]*\s*=(\s*(\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*(\s\))*)*(\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)(\s*\))*\s*;$"))
                return "RA";
            else if (Regex.IsMatch(linea, @"^[A-Za-z]+[0-9]*\s*=\s*(([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')\s*;$"))
                return "RC";
            else if (Regex.IsMatch(linea, @"^void\s+[A-Za-z]+[0-9]*\s*$"))
                return "void";
            else if (Regex.IsMatch(linea, @"^while\s*\(\s*(((((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*)\s*((==)|(!=)|(<)|(>)|(<=)|(>=))\s*((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*))|(((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*'))\s*((==)|(!=))\s*((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')))|([A-Za-z]+[0-9]*\s*((==)|(!=))\s*((true)|(false))))\s*(((&&)|(\|\|))\s*((((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*)\s*((==)|(!=)|(<)|(>)|(<=)|(>=))\s*((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*))|(((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*'))\s*((==)|(!=))\s*((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')))|([A-Za-z]+[0-9]*\s*((==)|(!=))\s*((true)|(false)))))*)+\s*\)\s*$"))
                return "while";
            else if (Regex.IsMatch(linea, @"^if\s*\(\s*(((((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*)\s*((==)|(!=)|(<)|(>)|(<=)|(>=))\s*((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*))|(((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*'))\s*((==)|(!=))\s*((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')))|([A-Za-z]+[0-9]*\s*((==)|(!=))\s*((true)|(false))))\s*(((&&)|(\|\|))\s*((((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*)\s*((==)|(!=)|(<)|(>)|(<=)|(>=))\s*((\()*\s*((\(\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)+\s*((\(|\))\s*)*([\+\-\*\/]{1})\s*)*([A-Za-z]+[0-9]*|[0-9]+|[0-9]+\.[0-9]+)\s*(\))*))|(((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*'))\s*((==)|(!=))\s*((([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')+\s*([\+]{1})\s*)*([A-Za-z]+[0-9]*|'[A-Za-z\s0-9]*')))|([A-Za-z]+[0-9]*\s*((==)|(!=))\s*((true)|(false)))))*)+\s*\)\s*$"))
                return "if";
            else if (Regex.IsMatch(linea, @"^else\s*$"))
                return "else";
            else if (Regex.IsMatch(linea, @"^call\s*[A-Za-z]+[0-9]*\s*;$"))
                return "call";
            else if (Regex.IsMatch(linea, @"^write\s*('[A-Za-z\s0-9]*'|[A-Za-z]+[0-9]*)\s*;$"))
                return "write";
            else if (Regex.IsMatch(linea, @"^read\s*[A-Za-z]+[0-9]*;$"))
                return "read";
            return string.Empty;
        }

        private void Parentesis(string linea, List<Token> tokens, int numeroLinea)
        {
            int cont = 0;
            foreach (var item in linea)
                cont = item == '(' ? cont + 1 : item == ')' ? cont - 1 : cont;
            if (cont != 0)
                tokens.Add(new Token("Error", "No ha sido posible detectar el número de paréntesis", 110, numeroLinea));
        }
    }
}
