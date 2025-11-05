using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS_BinaryConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (btnConvert.Text == "")
            {
                MessageBox.Show("Enter a number", "BinaryConverter", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnConvert.Focus();
            }
            else
            {
                    int binConvert = int.Parse(txtConvert.Text);
                    lblBinary.Text = Convert.ToString(binConvert, 2);
                    lblDecimal.Text = Convert.ToString(binConvert);
                    lblHexadecimal.Text = Convert.ToString(binConvert, 16);
                    lblOctal.Text = Convert.ToString(binConvert, 8);

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            DialogResult iExit;

            iExit = MessageBox.Show("Confirm if yu want to exit", "Binary Converter", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {

                Application.Exit();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtConvert.Clear();
            lblBinary.Text = "";
            lblDecimal.Text = "";
            lblHexadecimal.Text = "";
            lblOctal.Text = "";
        }

        private void txtConvert_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
