using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace Compi2
{
    public partial class FrmPrincipal : Form
    {

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void menuCompilar_Click(object sender, EventArgs e)
        {
            Tokens.Rows.Clear();
            Lexico Lexico = new Lexico();
            Lexico.AnalisisLexico(tbxCode.Text);
            List<Token> tokens = Lexico.tokens;

            if (Lexico.errores.Count == 0)
            {
                Semantico semantico = new Semantico();
                semantico.AnalizarSemantico(Lexico.tokens, Lexico.errores);

                formVarsPost varsPost = new formVarsPost(semantico.postfijo, semantico.variables.ToArray());
                varsPost.Show();
            }

            tokens.AddRange(Lexico.errores);
            foreach (Token tk in tokens)
            {
                Tokens.Rows.Add(tk.Name, tk.Lexema, tk.Linea, tk.Index);
                if (tk.Name == "Error")
                {
                    Tokens.Rows[Tokens.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Red;
                    Tokens.Rows[Tokens.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                }
            }

        }

        private void menuAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "txt files (*.txt)|*.txt";
            if (openFile.ShowDialog() == DialogResult.OK)
                tbxCode.Text = File.ReadAllText(openFile.FileName);
        }

        private void menuGuardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "txt files (*.txt)|*.txt";
            if (saveFile.ShowDialog() == DialogResult.OK)
                tbxCode.SaveFile(saveFile.FileName, RichTextBoxStreamType.PlainText);
        }
    }
}
