using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte Nota1 = byte.Parse(nt1.Text);
            byte Nota2 = byte.Parse(nt2.Text);
            byte Nota3 = byte.Parse(nt3.Text);
            byte Nota4 = byte.Parse(nt4.Text);
            float promedio = ((Nota1 + Nota2 + Nota3 + Nota4) / 4);
            MessageBox.Show("El resutado es " + promedio);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
