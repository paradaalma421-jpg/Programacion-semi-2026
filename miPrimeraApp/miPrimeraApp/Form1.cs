using System;
using System.Windows.Forms;

namespace miPrimeraApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMostrarSaludo_Click(object sender, EventArgs e)
        {
            string mensaje = "¡Hola! Bienvenido a mi primera aplicación de Programación I.";
            MessageBox.Show(mensaje, "Bienvenida", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
