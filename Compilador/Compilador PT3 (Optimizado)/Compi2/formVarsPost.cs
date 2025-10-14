using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Compi2
{
    public partial class formVarsPost : Form
    {
        public formVarsPost(List<string> postfijo, Array variables, List<string> prefijo)
        {
            InitializeComponent();
            Post.DataSource = postfijo;
            foreach (Variables variable in variables)
            {
                Variables.Rows.Add(variable.Variable.ToString(), variable.Tipo.ToString(), variable.Valor.ToString(), variable.Uso.ToString() );
                if (variable.Uso == false)
                {
                    Variables.Rows[Variables.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Red;
                    Variables.Rows[Variables.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                }
            }
            Intermedio.DataSource = prefijo;
        }

    }
}
