using System;
using System.Windows.Forms;

namespace PracticasEstructurasControl
{
    public partial class FrmEstructuras : Form
    {
        public FrmEstructuras()
        {
            InitializeComponent();
        }

        private void btnEvaluarEdad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAnios.Text.Trim(), out int anios) || anios < 0 || anios > 115)
            {
                MessageBox.Show("Escribe una edad numérica válida (0 a 115).", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string etapa;
            if (anios <= 11) etapa = "Infancia";
            else if (anios <= 17) etapa = "Adolescencia";
            else if (anios <= 59) etapa = "Adultez";
            else etapa = "Tercera edad";

            string permiso = anios >= 18 ? "Puede votar" : "Menor de edad";
            lblEtapa.Text = string.Format("Etapa: {0} | {1}", etapa, permiso);
        }

        private void btnGenerarSerie_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBase.Text.Trim(), out int numero) || numero == 0)
            {
                MessageBox.Show("Ingresa un número entero diferente de cero.", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstResultados.Items.Clear();

            if (rdbCicloWhile.Checked)
            {
                int k = 1;
                while (k <= 10)
                {
                    lstResultados.Items.Add($"while -> {numero} * {k} = {numero * k}");
                    k++;
                }
            }
            else if (rdbCicloDoWhile.Checked)
            {
                int k = 1;
                do
                {
                    lstResultados.Items.Add($"do-while -> {numero} * {k} = {numero * k}");
                    k++;
                } while (k <= 10);
            }
            else
            {
                for (int k = 1; k <= 10; k++)
                {
                    lstResultados.Items.Add($"for -> {numero} * {k} = {numero * k}");
                }
            }
        }
    }
}
