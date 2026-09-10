using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadisticaPOO
{
    public class CalculosEstadisticos
    {
        public double ObtenerMedia(IList<double> valores)
        {
            if (valores == null || valores.Count == 0) return 0;
            return valores.Sum() / valores.Count;
        }

        public double ObtenerVarianza(IList<double> valores)
        {
            if (valores == null || valores.Count == 0) return 0;
            double promedio = ObtenerMedia(valores);
            return valores.Select(v => Math.Pow(v - promedio, 2)).Average();
        }

        public double ObtenerDesviacionTipica(IList<double> valores)
        {
            return Math.Sqrt(ObtenerVarianza(valores));
        }

        public double ObtenerMediaArmonica(IList<double> valores)
        {
            if (valores == null || valores.Count == 0 || valores.Any(v => v == 0)) return 0;
            double sumaInversos = valores.Sum(v => 1.0 / v);
            return valores.Count / sumaInversos;
        }
    }
}
