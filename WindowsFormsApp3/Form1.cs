using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            bool rez2 = double.TryParse(textBox1.Text, out y);
            if (rez1 == false || rez2 == false)
            {
                MessageBox.Show("Был введён неверный формат числа в один из TextBox");
            }
            else
            {
                x = Convert.ToDouble(textBox1.Text);
                y = Convert.ToDouble(textBox2.Text);
                label4.Text = Convert.ToString((2 * ((5 * x) + (6 * y))) / 5);
            }
        }
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
