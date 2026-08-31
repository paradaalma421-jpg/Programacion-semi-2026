using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CalculadoraEstadistica
{
    public partial class FrmEstadistica : Form
    {
        public FrmEstadistica()
        {
            InitializeComponent();
        }

        private List<double> LeerSerie(string entrada)
        {
            var numeros = new List<double>();
            foreach (var parte in entrada.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (double.TryParse(parte.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    numeros.Add(val);
                }
            }
            numeros.Sort();
            return numeros;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            var lista = LeerSerie(txtDatos.Text);
            if (lista.Count == 0)
            {
                MessageBox.Show("Ingresa al menos un número separado por comas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double media = lista.Average();
            int mid = lista.Count / 2;
            double mediana = (lista.Count % 2 == 0) ? (lista[mid - 1] + lista[mid]) / 2.0 : lista[mid];
            double varianza = lista.Select(x => Math.Pow(x - media, 2)).Average();
            double desviacion = Math.Sqrt(varianza);
            double rango = lista.Last() - lista.First();

            lstSalida.Items.Clear();
            lstSalida.Items.Add($"Cantidad de datos: {lista.Count}");
            lstSalida.Items.Add($"Media aritmética: {media:F4}");
            lstSalida.Items.Add($"Mediana: {mediana:F4}");
            lstSalida.Items.Add($"Varianza: {varianza:F4}");
            lstSalida.Items.Add($"Desviación típica: {desviacion:F4}");
            lstSalida.Items.Add($"Rango: {rango:F4}");
        }
    }
}
