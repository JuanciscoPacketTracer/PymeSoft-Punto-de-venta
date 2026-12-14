using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using PymeSoft.UI;

namespace PymeSoft
{
    /// <summary>
    /// Genera reportes PDF con la identidad configurada del producto.
    /// Se renderiza cada página como imagen y se incrusta en un PDF JPEG,
    /// de modo que el logo, los acentos y los colores se conservan sin
    /// depender de fuentes o librerías externas.
    /// </summary>
    public static class ReportePdf
    {
        private const int AnchoPagina = 1240;
        private const int AltoPagina = 1754;
        private const int Margen = 60;
        private const int AltoFila = 34;
        private const int AltoCabeceraTabla = 44;

        public static string Generar(string ruta, string titulo, string subtitulo,
            DataTable tabla, string[] columnas, float[] pesos, string[] formatos, string resumen)
        {
            if (tabla == null || columnas == null || columnas.Length == 0)
                throw new ArgumentException("El reporte no tiene columnas para exportar.");

            int[] indices = new int[columnas.Length];
            for (int i = 0; i < columnas.Length; i++)
            {
                indices[i] = tabla.Columns.IndexOf(columnas[i]);
                if (indices[i] < 0)
                    throw new ArgumentException("No existe la columna " + columnas[i] + ".");
            }

            int filasPorPagina = (AltoPagina - 330 - 70) / AltoFila;
            if (filasPorPagina < 1) filasPorPagina = 1;
            int totalPaginas = Math.Max(1, (int)Math.Ceiling(tabla.Rows.Count / (double)filasPorPagina));

            List<Bitmap> paginas = new List<Bitmap>();
            CultureInfo cultura = CultureInfo.GetCultureInfo("es-MX");
            for (int pagina = 0; pagina < totalPaginas; pagina++)
            {
                Bitmap lienzo = new Bitmap(AnchoPagina, AltoPagina, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(lienzo))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    g.Clear(Color.White);

                    DibujarCabecera(g, titulo, subtitulo, cultura);
                    DibujarTabla(g, tabla, indices, columnas, pesos, formatos, cultura,
                        pagina, filasPorPagina, totalPaginas, resumen);
                    DibujarPie(g, pagina + 1, totalPaginas, cultura);
                }
                paginas.Add(lienzo);
            }

            EscribirPdf(ruta, paginas);
            foreach (Bitmap pagina in paginas)
                pagina.Dispose();
            return ruta;
        }

        private static void DibujarCabecera(Graphics g, string titulo, string subtitulo,
            CultureInfo cultura)
        {
            using (SolidBrush fondo = new SolidBrush(Theme.AzulProfundo))
                g.FillRectangle(fondo, 0, 0, AnchoPagina, 156);

            Rectangle logoRect = new Rectangle(Margen, 38, 80, 80);
            using (GraphicsPath path = Ui.RoundedRect(logoRect, 16))
            using (SolidBrush blanco = new SolidBrush(Color.White))
                g.FillPath(blanco, path);

            Image logo = Ui.Logo();
            if (logo != null)
            {
                float escala = Math.Min(70f / logo.Width, 70f / logo.Height);
                int ancho = Math.Max(1, (int)(logo.Width * escala));
                int alto = Math.Max(1, (int)(logo.Height * escala));
                int x = logoRect.X + (logoRect.Width - ancho) / 2;
                int y = logoRect.Y + (logoRect.Height - alto) / 2;
                g.DrawImage(logo, x, y, ancho, alto);
            }

            using (Font fuenteMarca = new Font(Theme.FontName, 25f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font fuenteDetalle = new Font(Theme.FontName, 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush suave = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
            {
                g.DrawString(AppConfig.NombreProducto, fuenteMarca, blanco,
                    new RectangleF(160, 42, 900, 40));
                g.DrawString("Reporte generado el " + DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm", cultura), fuenteDetalle, suave,
                    new RectangleF(160, 82, 900, 28));
            }

            using (Font fuenteTitulo = new Font(Theme.FontName, 28f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font fuenteSub = new Font(Theme.FontName, 15f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush texto = new SolidBrush(Theme.Texto))
            using (SolidBrush secundario = new SolidBrush(Theme.TextoSecundario))
            {
                g.DrawString(titulo, fuenteTitulo, texto, new RectangleF(Margen, 184, 1120, 44));
                if (!string.IsNullOrWhiteSpace(subtitulo))
                    g.DrawString(subtitulo, fuenteSub, secundario,
                        new RectangleF(Margen, 228, 1120, 30));
            }
        }

        private static void DibujarTabla(Graphics g, DataTable tabla, int[] indices,
            string[] columnas, float[] pesos, string[] formatos, CultureInfo cultura,
            int pagina, int filasPorPagina, int totalPaginas, string resumen)
        {
            int anchoDisponible = AnchoPagina - (Margen * 2);
            float sumaPesos = 0;
            for (int i = 0; i < pesos.Length; i++) sumaPesos += pesos[i];
            if (sumaPesos <= 0) sumaPesos = columnas.Length;

            int[] anchos = new int[columnas.Length];
            int usado = 0;
            for (int i = 0; i < anchos.Length; i++)
            {
                if (i == anchos.Length - 1)
                    anchos[i] = anchoDisponible - usado;
                else
                {
                    anchos[i] = (int)(anchoDisponible * (pesos[i] / sumaPesos));
                    usado += anchos[i];
                }
            }

            int y = 282;
            using (Font fuenteCabecera = new Font(Theme.FontName, 13f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font fuenteCelda = new Font(Theme.FontName, 12f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush cabecera = new SolidBrush(Theme.Azul))
            using (SolidBrush cabeceraTexto = new SolidBrush(Theme.AzulProfundo))
            using (SolidBrush texto = new SolidBrush(Theme.Texto))
            using (SolidBrush alterno = new SolidBrush(Theme.Fondo))
            using (Pen borde = new Pen(Theme.Borde))
            using (StringFormat formato = new StringFormat())
            {
                formato.Trimming = StringTrimming.EllipsisCharacter;
                formato.FormatFlags = StringFormatFlags.NoWrap;
                formato.LineAlignment = StringAlignment.Center;
                formato.Alignment = StringAlignment.Near;

                Rectangle rectCabecera = new Rectangle(Margen, y, anchoDisponible, AltoCabeceraTabla);
                g.FillRectangle(cabecera, rectCabecera);
                g.DrawRectangle(borde, rectCabecera);

                int x = Margen;
                for (int c = 0; c < columnas.Length; c++)
                {
                    Rectangle celda = new Rectangle(x + 8, y, anchos[c] - 10, AltoCabeceraTabla);
                    g.DrawString(columnas[c], fuenteCabecera, cabeceraTexto, celda, formato);
                    if (c > 0) g.DrawLine(borde, x, y, x, y + AltoCabeceraTabla);
                    x += anchos[c];
                }
                y += AltoCabeceraTabla;

                int inicio = pagina * filasPorPagina;
                int fin = Math.Min(tabla.Rows.Count, inicio + filasPorPagina);
                for (int r = inicio; r < fin; r++)
                {
                    if ((r - inicio) % 2 == 1)
                        g.FillRectangle(alterno, Margen, y, anchoDisponible, AltoFila);

                    x = Margen;
                    for (int c = 0; c < columnas.Length; c++)
                    {
                        string valor = Formatear(tabla.Rows[r][indices[c]], formatos[c], cultura);
                        Rectangle celda = new Rectangle(x + 8, y, anchos[c] - 10, AltoFila);
                        g.DrawString(valor, fuenteCelda, texto, celda, formato);
                        if (c > 0) g.DrawLine(borde, x, y, x, y + AltoFila);
                        x += anchos[c];
                    }
                    g.DrawLine(borde, Margen, y + AltoFila, Margen + anchoDisponible, y + AltoFila);
                    y += AltoFila;
                }

                g.DrawRectangle(borde, new Rectangle(Margen, 282, anchoDisponible,
                    AltoCabeceraTabla + ((fin - inicio) * AltoFila)));

                if (!string.IsNullOrWhiteSpace(resumen))
                {
                    using (Font fuenteResumen = new Font(Theme.FontName, 12f, FontStyle.Regular,
                        GraphicsUnit.Pixel))
                    using (SolidBrush suave = new SolidBrush(Theme.TextoSecundario))
                        g.DrawString(resumen, fuenteResumen, suave,
                            new RectangleF(Margen, y + 14, 600, 24));
                }
            }
        }

        private static void DibujarPie(Graphics g, int pagina, int totalPaginas,
            CultureInfo cultura)
        {
            int y = AltoPagina - 54;
            using (Pen borde = new Pen(Theme.Borde))
                g.DrawLine(borde, Margen, y - 10, AnchoPagina - Margen, y - 10);

            using (Font fuente = new Font(Theme.FontName, 11f, FontStyle.Regular,
                GraphicsUnit.Pixel))
            using (SolidBrush suave = new SolidBrush(Theme.TextoTenue))
            {
                g.DrawString(AppConfig.NombreProducto + " · " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm", cultura), fuente, suave,
                    new RectangleF(Margen, y, 700, 24));
                using (StringFormat derecha = new StringFormat())
                {
                    derecha.Alignment = StringAlignment.Far;
                    g.DrawString("Página " + pagina + " de " + totalPaginas, fuente, suave,
                        new RectangleF(AnchoPagina - Margen - 260, y, 260, 24), derecha);
                }
            }
        }

        private static string Formatear(object valor, string formato, CultureInfo cultura)
        {
            if (valor == null || valor == DBNull.Value)
                return string.Empty;

            if (!string.IsNullOrWhiteSpace(formato))
            {
                decimal numero;
                if (decimal.TryParse(Convert.ToString(valor, cultura), NumberStyles.Any,
                    cultura, out numero))
                {
                    if (formato.StartsWith("C", StringComparison.OrdinalIgnoreCase))
                        return numero.ToString("C2", cultura);
                    if (formato.StartsWith("N", StringComparison.OrdinalIgnoreCase))
                        return numero.ToString("N2", cultura);
                }
            }

            DateTime fecha;
            if (valor is DateTime && DateTime.TryParse(Convert.ToString(valor), out fecha))
                return fecha.ToString("dd/MM/yyyy", cultura);

            return Convert.ToString(valor, cultura);
        }

        private static void EscribirPdf(string ruta, List<Bitmap> paginas)
        {
            List<byte[]> objetos = new List<byte[]>();
            int total = paginas.Count;

            objetos.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>"));

            StringBuilder kids = new StringBuilder();
            for (int i = 0; i < total; i++)
            {
                if (i > 0) kids.Append(" ");
                kids.Append((5 + i * 3) + " 0 R");
            }
            objetos.Add(Ascii("<< /Type /Pages /Kids [" + kids + "] /Count " + total + " >>"));

            for (int i = 0; i < total; i++)
            {
                Bitmap pagina = paginas[i];
                int imageId = 3 + i * 3;
                int contentId = 4 + i * 3;
                int pageId = 5 + i * 3;

                using (MemoryStream imagen = new MemoryStream())
                {
                    pagina.Save(imagen, ImageFormat.Jpeg);
                    byte[] jpeg = imagen.ToArray();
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
                }

                string contenido = "q 595 0 0 842 0 0 cm /Im0 Do Q";
                byte[] contenidoBytes = Ascii(contenido);
                objetos.Add(Ascii("<< /Length " + contenidoBytes.Length +
                    " >>\nstream\n" + contenido + "\nendstream"));

                objetos.Add(Ascii("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " +
                    "/Resources << /XObject << /Im0 " + imageId + " 0 R >> >> " +
                    "/Contents " + contentId + " 0 R >>"));
            }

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
