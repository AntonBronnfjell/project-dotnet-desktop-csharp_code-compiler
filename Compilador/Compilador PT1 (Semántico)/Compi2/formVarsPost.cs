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
        public formVarsPost(List<string> postfijo, Array variables)
        {
            InitializeComponent();
            Post.DataSource = postfijo;
            Var.DataSource = variables;
        }

    }
}
