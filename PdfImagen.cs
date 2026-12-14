using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;

namespace PymeSoft
{
    /// <summary>PDF de una sola página a partir de una imagen, con tamaño de página configurable.</summary>
    public static class PdfImagen
    {
        public static void Guardar(string ruta, Bitmap pagina, float anchoPt, float altoPt)
        {
            byte[] jpeg;
            using (MemoryStream imagen = new MemoryStream())
            {
                pagina.Save(imagen, ImageFormat.Jpeg);
                jpeg = imagen.ToArray();
            }

            List<byte[]> objetos = new List<byte[]>();
            objetos.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>"));
            objetos.Add(Ascii("<< /Type /Pages /Kids [5 0 R] /Count 1 >>"));

            MemoryStream objetoImagen = new MemoryStream();
            byte[] cabecera = Ascii("<< /Type /XObject /Subtype /Image /Width " +
                pagina.Width + " /Height " + pagina.Height +
                " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " +
                jpeg.Length + " >>\nstream\n");
            objetoImagen.Write(cabecera, 0, cabecera.Length);
            objetoImagen.Write(jpeg, 0, jpeg.Length);
            byte[] fin = Ascii("\nendstream");
            objetoImagen.Write(fin, 0, fin.Length);
            objetos.Add(objetoImagen.ToArray());

            string contenido = "q " + anchoPt.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) +
                " 0 0 " + altoPt.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) +
                " 0 0 cm /Im0 Do Q";
            byte[] contenidoBytes = Ascii(contenido);
            objetos.Add(Ascii("<< /Length " + contenidoBytes.Length + " >>\nstream\n" +
                contenido + "\nendstream"));

            objetos.Add(Ascii("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " +
                anchoPt.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " " +
                altoPt.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "] " +
                "/Resources << /XObject << /Im0 3 0 R >> >> /Contents 4 0 R >>"));

            using (FileStream stream = new FileStream(ruta, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(Ascii("%PDF-1.4\n%\u00e2\u00e3\u00cf\u00d3\n"));
                long[] offsets = new long[objetos.Count + 1];
                for (int i = 0; i < objetos.Count; i++)
                {
                    offsets[i + 1] = stream.Position;
                    writer.Write(Ascii((i + 1) + " 0 obj\n"));
                    writer.Write(objetos[i]);
                    writer.Write(Ascii("\nendobj\n"));
                }

                long xref = stream.Position;
                writer.Write(Ascii("xref\n0 " + (objetos.Count + 1) + "\n"));
                writer.Write(Ascii("0000000000 65535 f \n"));
                for (int i = 1; i <= objetos.Count; i++)
                    writer.Write(Ascii(offsets[i].ToString("D10") + " 00000 n \n"));
                writer.Write(Ascii("trailer\n<< /Size " + (objetos.Count + 1) +
                    " /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF"));
            }
        }

        private static byte[] Ascii(string texto)
        {
            return Encoding.GetEncoding("ISO-8859-1").GetBytes(texto);
        }
    }
}
