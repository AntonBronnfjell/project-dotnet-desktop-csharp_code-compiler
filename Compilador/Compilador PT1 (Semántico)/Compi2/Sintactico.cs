using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Compi2
{
    class Sintactico
    {
        public void SepararLinea(string lexemas, int linea, List<Token> tokens)
        {
            if (lexemas == "}")
                tokens.Add(new Token("Llave Cerrante", lexemas, 203, linea));
            else if (lexemas == "{")
                tokens.Add(new Token("LLave Abriente", lexemas, 202, linea));
            else
            {
                Token token = null;
                List<string> lexemasSeparados = Regex.Split(lexemas, @"(void)|(main)|(int)|(decimal)|(string)|(metodo)|(read)|(write)|(while)|(else)|(if)|(\()|(\))|({)|(})|('[A-Za-z\s0-9]*')|([A-Za-z]+[0-9]*)|([0-9]+\.{1}[0-9]+)|([0-9]+)|(\+)|(\-)|(\*)|(\/)|(==)|(<=)|(>=)|(<)|(>)|(=)|(!=)|(&&)|(||)|(;)").ToList();//Se obtienen los componentes de la linea ingresada y se separan por medio de una expresion regular
                lexemasSeparados.RemoveAll(item => item == string.Empty || item == " ");
                foreach (string item in lexemasSeparados)
                {
                    switch (item)
                    {
                        case "void":
                            token = new Token("Metodo", item, 200, linea);
                            break;
                        case "Main":
                            token=new Token("Metodo", item, 201, linea);
                            break;
                        case "{":
                            token=new Token("LLave Abriente", item, 202, linea);
                            break;
                        case "int":
                            token=new Token("Dato numérico", item, 210, linea);
                            break;
                        case "decimal":
                            token=new Token("Dato numérico", item, 211, linea);
                            break;
                        case "string":
                            token=new Token("Dato Palabras", item, 212, linea);
                            break;
                        case "if":
                            token=new Token("if", item, 220, linea);
                            break;
                        case "else":
                            token=new Token("else", item, 221, linea);
                            break;
                        case "while":
                            token=new Token("while", item, 222, linea);
                            break;
                        case "(":
                            token=new Token("Paréntesis abierto", item, 223, linea);
                            break;
                        case ")":
                            token=new Token("Paréntesis cerrado", item, 224, linea);
                            break;
                        case ";":
                            token=new Token("Fin de línea", item, 225, linea);
                            break;
                        case "call":
                            token = new Token("call", item, 230, linea);
                            break;
                        case "read":
                            token=new Token("read", item, 231, linea);
                            break;
                        case "write":
                            token=new Token("write", item, 232, linea);
                            break;
                        case "=":
                            token=new Token("Operador aritmético", item, 240, linea);
                            break;
                        case "+":
                            token = new Token("Operador aritmético", item, 241, linea);
                            break;
                        case "-":
                            token = new Token("Operador aritmético", item, 242, linea);
                            break;
                        case "*":
                            token = new Token("Operador aritmético", item, 243, linea);
                            break;
                        case "/":
                            token = new Token("Operador aritmético", item, 244, linea);
                            break;
                        case "<":
                            token=new Token("Operador relacional", item, 246, linea);
                            break;
                        case ">":
                            token=new Token("Operador relacional", item, 247, linea);
                            break;
                        case "<=":
                            token=new Token("Operador relacional", item, 248, linea);
                            break;
                        case ">=":
                            token=new Token("Operador relacional", item, 249, linea);
                            break;
                        case "==":
                            token=new Token("Operador relacional", item, 250, linea);
                            break;
                        case "!=":
                            token=new Token("Operador relacional", item, 251, linea);
                            break;
                        case "&&":
                            token=new Token("Operador relacional", item, 252, linea);
                            break;
                        case "||":
                            token=new Token("Operador relacional", item, 253, linea);
                            break;
                        default:
                            if (Regex.IsMatch(item, @"^'[A-Za-z\s0-9]*'$"))//Texto
                                token=new Token("Texto", item, 260, linea);
                            else if (Regex.IsMatch(item, @"^[0-9]+\.{1}[0-9]+$"))//Numero decimal
                                token=new Token("Numero decimal", item, 261, linea);
                            else if (Regex.IsMatch(item, @"^[0-9]+$"))//Numero Entero
                                token=new Token("Numero entero", item, 262, linea);
                            else if (Regex.IsMatch(item, @"[A-Za-z]+[0-9]*"))//Variable
                                token=new Token("Identificador", item, 263, linea);
                            break;
                    }
                    tokens.Add(token);
                }
            }
        }
    }
}
