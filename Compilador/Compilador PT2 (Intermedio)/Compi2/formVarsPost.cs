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
            Variable.DataSource = variables;
            Intermedio.DataSource = prefijo;
        }

    }
}
