using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Primeiro_Projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Clique_Click(object sender, EventArgs e)
        {
        MessageBox.Show("Acesso Negado!!!","Erro!", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);

        }
    }
}
