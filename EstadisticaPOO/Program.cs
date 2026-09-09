using System;
using System.Windows.Forms;

namespace EstadisticaPOO
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmEstadisticaPOO());
        }
    }
}
