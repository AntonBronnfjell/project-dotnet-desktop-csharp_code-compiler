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
        bool[] metodos = new bool[3]; //Salto de línea, leer numeros, imprimir numeros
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
            prefijo.Add("\n");
            prefijo.Add(".code");
            prefijo.Add("call Main");
            prefijo.Add("hlt");

            for (int i = 0; i < postfijo.Count; i++)
            {
                switch (postfijo[i])
                {
                    case "*":
                    case "/":
                        string temporalMULDIV = "temp" + temporales;

                        prefijo.Add("mov ax, " + postfijo[i - 2]);
                        prefijo.Add("mov bx, " + postfijo[i - 1]);
                        prefijo.Add(Ensamblador(postfijo[i]) + " bx");
                        prefijo.Add("mov " + temporalMULDIV + ", ax");
                        temporales++;
                        postfijo[i - 2] = temporalMULDIV;
                        postfijo.RemoveRange(i - 1, 2);
                        i -= 2;
                        break;
                    case "+":
                    case "-":
                        string temporal = "temp" + temporales;

                        prefijo.Add("mov ax, " + postfijo[i - 2]);
                        prefijo.Add("mov " + temporal + ", ax");
                        prefijo.Add("mov ax, " + postfijo[i - 1]);
                        prefijo.Add(Ensamblador(postfijo[i]) + " " + temporal + ", ax");
                        temporales++;
                        postfijo[i - 2] = temporal;
                        postfijo.RemoveRange(i - 1, 2);
                        i -= 2;
                        break;
                    case "=":
                        if (temporalmayor < temporales)
                            temporalmayor = temporales;
                        prefijo.Add("mov ax, " + postfijo[i - 1]);
                        prefijo.Add("mov " + postfijo[i - 2] + ", ax");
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
                        prefijo.Add("mov ax, " + postfijo[i - 2]);
                        prefijo.Add("cmp ax, " + postfijo[i - 1]);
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
                        metodos[0] = metodos[1] = true;
                        prefijo.Add("call Leer");
                        prefijo.Add("mov " + postfijo[i + 1] + ", ax");
                        prefijo.Add("call Lineas");
                        postfijo.RemoveRange(i, 2);
                        i--;
                        break;
                    case "write":
                        string mensaje = postfijo[i + 1];
                        if (mensaje.Contains("\'") == true)
                        {
                            mensaje = mensaje.Replace("\'", "");
                            for (int j = 0; j < mensaje.Length; j++)
                            {
                                prefijo.Add("mov ah, 02h");
                                prefijo.Add("mov dx, '" + mensaje[j] + "'");
                                prefijo.Add("int 21h");
                            }
                            prefijo.Add("call Lineas");
                            metodos[1] = true;
                        }
                        else
                        {
                            metodos[1] = metodos[2] = true;
                            prefijo.Add("mov ax, " + mensaje);
                            prefijo.Add("call Print");
                            prefijo.Add("call Lineas");
                        }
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

            if (metodos[0] == true)
                Lineas();
            if (metodos[1] == true)
                Leer();
            if (metodos[2] == true)
                Print();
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
        }

        private void Lineas()
        {
            prefijo.Add("\n");
            prefijo.Add("Lineas proc");
            prefijo.Add("mov dx, 13");
            prefijo.Add("mov ah, 02h");
            prefijo.Add("int 21h");
            prefijo.Add("mov dx, 10");
            prefijo.Add("mov ah, 02h");
            prefijo.Add("int 21h");
            prefijo.Add("ret");
            prefijo.Add("Lineas endp");
        }

        private void Leer()
        {
            prefijo.Add("\n");
            prefijo.Add("Leer proc");
            prefijo.Add("numero:");
            prefijo.Add("mov ah, 01h");
            prefijo.Add("int 21h");
            prefijo.Add("mov ah, 0");
            prefijo.Add("sub ax, 48");
            prefijo.Add("cmp ax, 0FFDDh");
            prefijo.Add("je enter");
            prefijo.Add("cmp si, 2");
            prefijo.Add("je impar");
            prefijo.Add("cmp si, 0");
            prefijo.Add("jne par");
            prefijo.Add("mov bl, 10");
            prefijo.Add("mul bl");
            prefijo.Add("push ax");
            prefijo.Add("mov si, 1");
            prefijo.Add("jmp numero");
            prefijo.Add("par:");
            prefijo.Add("pop bx");
            prefijo.Add("add ax, bx");
            prefijo.Add("push ax");
            prefijo.Add("mov si, 2");
            prefijo.Add("jmp numero");
            prefijo.Add("impar:");
            prefijo.Add("pop bx");
            prefijo.Add("push ax");
            prefijo.Add("mov ax, bx");
            prefijo.Add("mov bl, 10");
            prefijo.Add("mul bl");
            prefijo.Add("pop bx");
            prefijo.Add("add ax, bx");
            prefijo.Add("push ax");
            prefijo.Add("jmp numero");
            prefijo.Add("enter:");
            prefijo.Add("cmp si, 1");
            prefijo.Add("je uno");
            prefijo.Add("pop ax");
            prefijo.Add("jmp linea");
            prefijo.Add("uno:");
            prefijo.Add("pop ax");
            prefijo.Add("mov bl, 10");
            prefijo.Add("div bl");
            prefijo.Add("linea:");
            prefijo.Add("mov si, 0");
            prefijo.Add("ret");
            prefijo.Add("Leer endp");
        }

        private void Print()
        {
            prefijo.Add("\n");
            prefijo.Add("Print proc");
            prefijo.Add("mov cx, 0");
            prefijo.Add("mov dx, 0");
            prefijo.Add("label1:");
            prefijo.Add("cmp ax, 0");
            prefijo.Add("je print1");
            prefijo.Add("mov bx, 10");
            prefijo.Add("div bx");
            prefijo.Add("push dx");
            prefijo.Add("inc cx");
            prefijo.Add("xor dx, dx");
            prefijo.Add("jmp label1");
            prefijo.Add("print1:");
            prefijo.Add("cmp cx, 0");
            prefijo.Add("je exit");
            prefijo.Add("pop dx");
            prefijo.Add("add dx, 48");
            prefijo.Add("mov ah, 02h");
            prefijo.Add("int 21h");
            prefijo.Add("dec cx");
            prefijo.Add("jmp print1");
            prefijo.Add("exit:");
            prefijo.Add("ret");
            prefijo.Add("Print endp");
        }
    }
}
