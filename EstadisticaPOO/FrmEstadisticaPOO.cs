using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace EstadisticaPOO
{
    public partial class FrmEstadisticaPOO : Form
    {
        private readonly CalculosEstadisticos _estadistica = new CalculosEstadisticos();

        public FrmEstadisticaPOO()
        {
            InitializeComponent();
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            try
            {
                double[] datos = txtSerieDatos.Text
                    .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => double.Parse(s.Trim(), CultureInfo.InvariantCulture))
                    .ToArray();

                if (datos.Length == 0)
                {
                    MessageBox.Show("Escribe al menos un valor numérico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lstResultados.Items.Clear();
                lstResultados.Items.Add($"Media aritmética: {_estadistica.ObtenerMedia(datos):F4}");
                lstResultados.Items.Add($"Varianza: {_estadistica.ObtenerVarianza(datos):F4}");
                lstResultados.Items.Add($"Desviación típica: {_estadistica.ObtenerDesviacionTipica(datos):F4}");
                lstResultados.Items.Add($"Media armónica: {_estadistica.ObtenerMediaArmonica(datos):F4}");
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que todos los elementos sean números válidos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtSerieDatos.Clear();
            lstResultados.Items.Clear();
            txtSerieDatos.Focus();
        }
    }
}
