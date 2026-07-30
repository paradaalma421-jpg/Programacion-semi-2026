using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace calculadora_basica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double CalcularFactorial(int valor)
        {
            double acumulado = 1;
            int contador = 2;
            while (contador <= valor)
            {
                acumulado *= contador;
                contador++;
            }
            return acumulado;
        }

        private void btnNum1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtNum1.Text, out double a))
            {
                MessageBox.Show("Ingrese un primer número válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double b = 0;
            if (!rdbfactrial.Checked && !double.TryParse(txtNum2.Text, out b))
            {
                MessageBox.Show("Ingrese un segundo número válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double total = 0;
            if (rdbsuma.Checked) total = a + b;
            else if (rdbresta.Checked) total = a - b;
            else if (rdbmulti.Checked) total = a * b;
            else if (rdbdivi.Checked) total = (b != 0) ? a / b : 0;
            else if (rdbexpo.Checked) total = Math.Pow(a, b);
            else if (rdbraiz.Checked) total = (b != 0) ? Math.Pow(a, 1.0 / b) : 0;
            else if (rdbfactrial.Checked) total = CalcularFactorial((int)Math.Max(0, a));

            lbl4.Text = total.ToString("0.####");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}
