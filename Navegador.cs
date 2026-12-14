using System;
using System.Diagnostics;
using System.IO;

namespace PymeSoft
{
    /// <summary>Abre un PDF en el navegador instalado, con respaldo al visor predeterminado.</summary>
    public static class Navegador
    {
        public static bool AbrirPdf(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
                return false;

            try
            {
                string programaX86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)");
                string programa = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string[] candidatos = new string[]
                {
                    Path.Combine(programaX86 ?? string.Empty, "Microsoft", "Edge", "Application", "msedge.exe"),
                    Path.Combine(programa ?? string.Empty, "Microsoft", "Edge", "Application", "msedge.exe"),
                    Path.Combine(programa ?? string.Empty, "Google", "Chrome", "Application", "chrome.exe"),
                    Path.Combine(programaX86 ?? string.Empty, "Google", "Chrome", "Application", "chrome.exe"),
                    Path.Combine(programa ?? string.Empty, "Mozilla Firefox", "firefox.exe"),
                    Path.Combine(programaX86 ?? string.Empty, "Mozilla Firefox", "firefox.exe")
                };

                foreach (string navegador in candidatos)
                {
                    if (!string.IsNullOrWhiteSpace(navegador) && File.Exists(navegador))
                    {
                        Process.Start(navegador, "\"" + ruta + "\"");
                        return true;
                    }
                }

                Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
