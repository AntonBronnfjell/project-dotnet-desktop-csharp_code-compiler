using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compi2
{
    class Intermedio
    {
        public List<string> data = new List<string>();
        List<string> prefijo = new List<string>();
        int mayorTemporal = 1;
        string[] simbolosEnsamblador = { "+", "add", "-", "sub", "/", "div", "*", "mul", "!=", "je", "==", "jne", "<", "jge", ">", "jle", "<=", "jg", ">=", "jl", "||", "or", "&&", "and" };
        public void Prefijo(List<string> postfijo, List<Variables> variables)
        {
            GenerarIntermedio(postfijo);
            data.Add(".data");
            DataSegment(variables);
            AgregarTemporales();
            data.AddRange(prefijo);
        }

        private void DataSegment(List<Variables> variables)
        {
            foreach (Variables vars in variables)
            {
                if (vars.Tipo != "metodo")
                {
                    if (vars.Uso == true)
                    {
                        data.Add(string.Format("{0} {1}", vars.Variable, vars.Tipo == "string" ? "db 0ah, 0dh, '', '$'" : "dw 0"));
                    }
                }
            }
        }

        private void GenerarIntermedio(List<string> postfijo)
        {
            int temporales = 1, condiciones = 1, temporalmayor = 0;
            string metodo = "";
            prefijo.Add(".code");
            prefijo.Add("mov ax, @data");
            prefijo.Add("mov ds, ax");
            prefijo.Add("call iniciar");
            prefijo.Add("hlt");

            for (int i = 0; i < postfijo.Count; i++)
            {
                switch (postfijo[i])
                {
                    case "*":
                    case "+":
                    case "-":
                    case "/":
                        string temporal = "temp" + temporales;
                        prefijo.Add("mov " + temporal + ", " + postfijo[i - 2]);
                        prefijo.Add(Ensamblador(postfijo[i]) + " " + temporal + ", " + postfijo[i - 1]);
                        temporales++;
                        postfijo[i - 2] = temporal;
                        postfijo.RemoveRange(i - 1, 2);
                        i -= 2;
                        break;
                    case "=":
                        if (temporalmayor < temporales)
                            temporalmayor = temporales;
                        prefijo.Add("mov " + postfijo[i - 2] + ", " + postfijo[i - 1]);
                        temporales = 1;
                        postfijo.RemoveRange(i - 2, 3);
                        i -= 3;
                        break;
                    case "==":
                    case "!=":
                    case "<":
                    case ">":
                    case ">=":
                    case "<=":
                        prefijo.Add("cmp " + postfijo[i - 2] + ", " + postfijo[i - 1]);
                        if (postfijo[i + 1].Contains("i_") == true)
                        {
                            if (postfijo[i + 1].Contains("while") == true)
                                prefijo.Add(Ensamblador(postfijo[i]) + " f_while" + postfijo[i + 1].Replace("i_while", ""));
                            else if (postfijo[i + 1].Contains("if") == true)
                                prefijo.Add(Ensamblador(postfijo[i]) + " else" + postfijo[i + 1].Replace("i_if", ""));
                            postfijo.RemoveRange(i - 2, 3);
                            condiciones = 1;
                            i -= 3;
                        }
                        else
                        {
                            prefijo.Add("mov temp" + condiciones + ", SF");
                            postfijo.Insert(i + 1, "temp" + condiciones);
                            postfijo.RemoveRange(i - 2, 3);
                            i -= 2;
                            condiciones++;
                            if (postfijo[i + 1] == "&&" || postfijo[i + 1] == "||")
                            {
                                prefijo.Add(Ensamblador(postfijo[i + 1]) + " " + postfijo[i - 1] + ", " + postfijo[i]);
                                postfijo.RemoveRange(i - 1, 3);
                                condiciones = 1;
                                i -= 2;
                            }
                        }
                        break;
                    case "call":
                        
                        prefijo.Add("call " + postfijo[i + 1]);
                        postfijo.RemoveRange(i, 2);
                        i--;
                        break;
                    case "read":
                    case "write":
                        prefijo.Add("mov ah, " + (postfijo[i] == "read" ? "0ah" : "09h"));
                        prefijo.Add("mov dx, " + postfijo[i + 1]);
                        prefijo.Add("int 21h");
                        postfijo.RemoveRange(i, 2);
                        i--;
                        break;
                    default:
                        bool entro = false;
                        if (postfijo[i].Contains("i_void") == true)
                        {
                            prefijo.Add("\n");
                            metodo = postfijo[i - 1];
                            prefijo.Add(metodo + " proc");
                            postfijo.RemoveRange(i - 2, 3);
                            i -= 3;
                        }
                        else if ((postfijo[i].Length >= 2 && postfijo[i].Substring(0, 2) == "if") || (postfijo[i].Length >= 5 && postfijo[i].Substring(0, 5) == "while")
                            || (postfijo[i].Length >= 4 && postfijo[i].Substring(0, 4) == "else"))
                        {
                            prefijo.Add(postfijo[i] + ":");
                            entro = true;
                        }
                        else if (postfijo[i].Contains("f_if") == true)
                        {
                            prefijo.Add(postfijo[i] + ":");
                            prefijo.Add("jmp f_else" + postfijo[i].Replace("f_if", ""));
                            entro = true;
                        }
                        else if (postfijo[i].Contains("f_while") == true)
                        {
                            prefijo.Add("jmp while" + postfijo[i].Replace("f_while", ""));
                            prefijo.Add(postfijo[i] + ":");
                            entro = true;
                        }
                        else if (postfijo[i].Contains("f_else") == true)
                        {
                            prefijo.Add(postfijo[i] + ":");
                            entro = true;
                        }
                        else if (postfijo[i].Contains("f_void") == true)
                        {
                            prefijo.Add("ret");
                            prefijo.Add(metodo + " endp");
                            entro = true;
                        }
                        if (entro == true)
                        {
                            postfijo.RemoveAt(i);
                            i--;
                        }
                        break;
                }
            }
            mayorTemporal = temporalmayor;
        }

        private string Ensamblador(string operador)
        {
            for (int i = 0; i < simbolosEnsamblador.Length; i+=2)
            {
                if (operador == simbolosEnsamblador[i])
                    return simbolosEnsamblador[i + 1];
            }
            return "";
        }

        private void AgregarTemporales()
        {
            for (int i = 0; i < mayorTemporal; i++)
                data.Add("temp" + (i + 1) + " dw 0");
            data.Add("");
        }
    }
}
