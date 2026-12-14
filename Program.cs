using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PymeSoft
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppConfig.Cargar();
            Application.Run(new FrmAcceso());
        }
    }
}
