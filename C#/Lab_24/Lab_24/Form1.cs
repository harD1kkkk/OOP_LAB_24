using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBinary_Click(object sender, EventArgs e)
        {
            txtOutput.Text = Lab24_2.Run();
        }

        private void btnText_Click(object sender, EventArgs e)
        {
            txtOutput.Text = Lab24_3.Run();
        }

        private void txtOutput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
