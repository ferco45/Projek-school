using System;
using System.Windows.Forms;

namespace Kalkulator_Sederhana_Ver__2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /* Bagian Button gitu gitu */
        
        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = "+";
            textBox3.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = "-";
            textBox3.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Text = "*";
            textBox3.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Text = "/";
            textBox3.Focus();
        }

        /* Bagian Intinya aja*/

        private void button5_Click(object sender, EventArgs e)
        {
            double angka1 = Convert.ToDouble(textBox1.Text);
            double angka2 = Convert.ToDouble(textBox3.Text);
            double hasil = 0;

            if (textBox2.Text == "+")
            {
                hasil = angka1 + angka2;
            }
            else if (textBox2.Text == "-")
            {
                hasil = angka1 - angka2;
            }
            else if (textBox2.Text == "*")
            {
                hasil = angka1 * angka2;
            }
            else if (textBox2.Text == "/")
            {
                hasil = angka1 / angka2;
            }
            label1.Text = hasil.ToString();
        }

        /* Bagian Clear */

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            label1.Text = "0";
            textBox1.Focus();
        }
    }
}