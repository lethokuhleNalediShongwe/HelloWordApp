using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelloWordApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;

            if (name == "")
            {
                lblOutput.Text = "Hello World";
            }
            else
            {
                lblOutput.Text = "Hello" + "!";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            lblOutput.Text = "";
        }
    }
}
