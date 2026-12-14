using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Drawing;
using System.Drawing.Printing;

namespace PymeSoft
{
    class ClsTicket
    {
        ArrayList headerLines = new ArrayList();
        ArrayList subHeaderLines = new ArrayList();
        ArrayList items = new ArrayList();
        ArrayList totales = new ArrayList();
        ArrayList footerLines = new ArrayList();
        private Image headerImage = null;
        int count = 0;
        int maxChar = 35;
        int maxCharDescription = 20;
        int imageHeight = 0;
        float leftMargin = 0;
        float topMargin = 3;
        string fontName = "Lucida Console";
        int fontSize = 6;
        Font printFont = null;
        SolidBrush myBrush = new SolidBrush(Color.Black);
        Graphics gfx = null;
        string line = null;
        public Image HeaderImage
        {
            get { return headerImage; }
            set { if (headerImage != value) headerImage = value; }
        }
        public int MaxChar
        {
            get { return maxChar; }
            set { if (value != maxChar) maxChar = value; }
        }
        public int MaxCharDescription
        {
            get { return maxCharDescription; }
            set { if (value != maxCharDescription) maxCharDescription = value; }
        }
        public int FontSize
        {
            get { return fontSize; }
            set { if (value != fontSize) fontSize = value; }
        }
        public string FontName
        {
            get { return fontName; }
            set { if (value != fontName) fontName = value; }
        }
        public void AddHeaderLine(string line)
        {
            headerLines.Add(line);
        }
        public void AddSubHeaderLine(string line)
        {
            subHeaderLines.Add(line);
        }
        public void AddItem(string cantidad, string item, string price)
        {
            OrderItem newItem = new OrderItem('?');
            items.Add(newItem.GenerateItem(cantidad, item, price));
        }
        public void AddTotal(string name, string price)
        {
            OrderTotal newTotal = new OrderTotal('?');
            totales.Add(newTotal.GenerateTotal(name, price));
        }
        public void AddFooterLine(string line)
        {
            footerLines.Add(line);
        }
        private string AlignRightText(int lenght)
        {
            string espacios = "";
            int spaces = maxChar - lenght;
            for (int x = 0; x < spaces; x++)
                espacios += " ";
            return espacios;
        }
        private string DottedLine()
        {
            string dotted = "";
            for (int x = 0; x < maxChar; x++)
                dotted += "=";
            return dotted;
        }
        public bool PrinterExists(string impresora)
        {
            foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            {
                if (impresora == strPrinter)
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Genera un ticket PDF angosto con el logo a un tamaño legible.
        /// </summary>
        public void GuardarPdf(string ruta)
        {
            const int ancho = 480;
            Bitmap lienzo = new Bitmap(ancho, 3000);
            float y = 18f;
            using (Graphics g = Graphics.FromImage(lienzo))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                if (headerImage != null)
                {
                    float maxAncho = 92f;
                    float maxAlto = 88f;
                    float escala = Math.Min(maxAncho / headerImage.Width, maxAlto / headerImage.Height);
                    int anchoLogo = Math.Max(1, (int)(headerImage.Width * escala));
                    int altoLogo = Math.Max(1, (int)(headerImage.Height * escala));
                    g.DrawImage(headerImage, (ancho - anchoLogo) / 2, (int)y, anchoLogo, altoLogo);
                    y += altoLogo + 12f;
                }

                using (Font fuente = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Pixel))
                using (Font fuenteBold = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (Font fuenteItem = new Font("Consolas", 10f, FontStyle.Regular, GraphicsUnit.Pixel))
                using (SolidBrush negro = new SolidBrush(Color.Black))
                using (SolidBrush gris = new SolidBrush(Color.FromArgb(90, 90, 90)))
                using (Pen linea = new Pen(Color.FromArgb(150, 150, 150)))
                {
                    foreach (string header in headerLines)
                    {
                        if (header.Trim().Length == 0) continue;
                        bool titulo = header == Convert.ToString(headerLines[0]);
                        y += DibujarTexto(g, header, titulo ? fuenteBold : fuente, negro,
                            18f, y, ancho - 36f);
                    }

                    y += 6f;
                    if (items.Count > 0)
                    {
                        g.DrawString("CANT  DESCRIPCIÓN", fuenteBold, negro, 18f, y);
                        g.DrawString("IMPORTE", fuenteBold, negro, ancho - 112f, y);
                        y += 17f;
                        g.DrawLine(linea, 18f, y, ancho - 18f, y);
                        y += 7f;

                        OrderItem ordIt = new OrderItem('?');
                        foreach (string item in items)
                        {
                            string cantidad = ordIt.GetItemCantidad(item);
                            string nombre = ordIt.GetItemName(item);
                            string precio = ordIt.GetItemPrice(item);
                            float alturaNombre = g.MeasureString(nombre, fuenteItem,
                                new SizeF(ancho - 170f, 1000f)).Height;
                            g.DrawString(cantidad, fuenteItem, negro, 18f, y);
                            g.DrawString(nombre, fuenteItem, negro,
                                new RectangleF(66f, y, ancho - 180f, Math.Max(16f, alturaNombre + 2f)));
                            g.DrawString(precio, fuenteItem, negro, ancho - 112f, y);
                            y += Math.Max(17f, alturaNombre + 3f);
                        }
                        y += 6f;
                        g.DrawLine(linea, 18f, y, ancho - 18f, y);
                        y += 8f;
                    }

                    OrderTotal ordTot = new OrderTotal('?');
                    foreach (string total in totales)
                    {
                        string nombre = ordTot.GetTotalName(total);
                        string valor = ordTot.GetTotalCantidad(total);
                        g.DrawString(nombre, fuente, gris, 210f, y);
                        g.DrawString(valor, fuenteBold, negro, ancho - 112f, y);
                        y += 17f;
                    }

                    y += 8f;
                    g.DrawLine(linea, 18f, y, ancho - 18f, y);
                    y += 8f;

                    foreach (string footer in footerLines)
                    {
                        if (footer.Trim().Length == 0) continue;
                        y += DibujarTexto(g, footer, fuente, gris, 18f, y, ancho - 36f);
                    }
                }
            }

            int alto = Math.Max(360, Math.Min(3000, (int)Math.Ceiling(y) + 18));
            Bitmap recorte = new Bitmap(ancho, alto);
            using (Graphics g = Graphics.FromImage(recorte))
                g.DrawImage(lienzo, 0, 0, new Rectangle(0, 0, ancho, alto), GraphicsUnit.Pixel);
            lienzo.Dispose();

            try
            {
                PdfImagen.Guardar(ruta, recorte, 226.77f, alto * 72f / 150f);
            }
            finally
            {
                recorte.Dispose();
            }
        }

        private static float DibujarTexto(Graphics g, string texto, Font fuente, Brush brush,
            float x, float y, float ancho)
        {
            SizeF tamano = g.MeasureString(texto, fuente, new SizeF(ancho, 1000f));
            g.DrawString(texto, fuente, brush, new RectangleF(x, y, ancho, tamano.Height + 2f));
            return tamano.Height + 2f;
        }

        public void PrintTicket(string impresora)
        {
            printFont = new Font(fontName, fontSize, FontStyle.Regular);
            PrintDocument pr = new PrintDocument();
            pr.PrinterSettings.PrinterName = impresora;
            pr.PrintPage += new PrintPageEventHandler(pr_PrintPage);
            pr.Print();
        }
        private void pr_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            gfx = e.Graphics;
            DrawImage();
            DrawHeader();
            DrawSubHeader();
            DrawItems();
            DrawTotales();
            DrawFooter();
            if (headerImage != null)
            {
                HeaderImage.Dispose();
                headerImage.Dispose();
            }
        }
        private float YPosition()
        {
            return topMargin + (count * printFont.GetHeight(gfx) + imageHeight);
        }
        private void DrawImage()
        {
            if (headerImage != null)
            {
                try
                {
                    float maxAncho = 35f;
                    float maxAlto = 20f;
                    float escala = Math.Min(maxAncho / headerImage.Width, maxAlto / headerImage.Height);
                    float ancho = Math.Max(1f, headerImage.Width * escala);
                    float alto = Math.Max(1f, headerImage.Height * escala);
                    gfx.DrawImage(headerImage, leftMargin, YPosition(), ancho, alto);
                    imageHeight = (int)Math.Ceiling(alto) + 3;
                }
                catch (Exception)
                {
                }
            }
        }
        private void DrawHeader()
        {
            foreach (string header in headerLines)
            {
                if (header.Length > maxChar)
                {
                    int currentChar = 0;
                    int headerLenght = header.Length;

                    while (headerLenght > maxChar)
                    {
                        line = header.Substring(currentChar, maxChar);
                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                        currentChar += maxChar;
                        headerLenght -= maxChar;
                    }
                    line = header;
                    gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
                else
                {
                    line = header;
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
            }
            DrawEspacio();
        }
        private void DrawSubHeader()
        {
            foreach (string subHeader in subHeaderLines)
            {
                if (subHeader.Length > maxChar)
                {
                    int currentChar = 0;
                    int subHeaderLenght = subHeader.Length;
                    while (subHeaderLenght > maxChar)
                    {
                        line = subHeader;
                        gfx.DrawString(line.Substring(currentChar, maxChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                        currentChar += maxChar;
                        subHeaderLenght -= maxChar;
                    }
                    line = subHeader;
                    gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
                else
                {
                    line = subHeader;
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                    line = DottedLine();
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
            }
            DrawEspacio();
        }
        private void DrawItems()
        {
            if (items.Count > 0)
            {
                OrderItem ordIt = new OrderItem('?');
                gfx.DrawString("CANT  DESCRIPCION           IMPORTE", printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                count++;
                DrawEspacio();
                foreach (string item in items)
                {
                    line = ordIt.GetItemCantidad(item);
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    line = ordIt.GetItemPrice(item);
                    line = AlignRightText(line.Length) + line;
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    string name = ordIt.GetItemName(item);
                    leftMargin = 0;
                    if (name.Length > maxCharDescription)
                    {
                        int currentChar = 0;
                        int itemLenght = name.Length;
                        while (itemLenght > maxCharDescription)
                        {
                            line = ordIt.GetItemName(item);
                            gfx.DrawString("      " + line.Substring(currentChar, maxCharDescription), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                            count++;
                            currentChar += maxCharDescription;
                            itemLenght -= maxCharDescription;
                        }
                        line = ordIt.GetItemName(item);
                        gfx.DrawString("      " + line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        gfx.DrawString("      " + ordIt.GetItemName(item), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                }
                leftMargin = 0;
                DrawEspacio();
                line = DottedLine();
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                count++;
                DrawEspacio();
            }
        }
        private void DrawTotales()
        {
            OrderTotal ordTot = new OrderTotal('?');
            foreach (string total in totales)
            {
                line = ordTot.GetTotalCantidad(total);
                line = AlignRightText(line.Length) + line;
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                leftMargin = 0;
                line = "      " + ordTot.GetTotalName(total);
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                count++;
            }
            leftMargin = 0;
            DrawEspacio();
            DrawEspacio();
        }
        private void DrawFooter()
        {
            foreach (string footer in footerLines)
            {
                if (footer.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = footer.Length;
                    while (footerLenght > maxChar)
                    {
                        line = footer;
                        gfx.DrawString(line.Substring(currentChar, maxChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    line = footer;
                    gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
                else
                {
                    line = footer;
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
            }
            leftMargin = 0;
            DrawEspacio();
        }
        private void DrawEspacio()
        {
            line = "";
            gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
            count++;
        }
    }
    public class OrderItem
    {
        char[] delimitador = new char[] { '?' };
        public OrderItem(char delimit)
        {
            delimitador = new char[] { delimit };
        }
        public string GetItemCantidad(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[0];
        }
        public string GetItemName(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[1];
        }
        public string GetItemPrice(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[2];
        }
        public string GenerateItem(string cantidad, string itemName, string price)
        {
            return cantidad + delimitador[0] + itemName + delimitador[0] + price;
        }
    }

    public class OrderTotal
    {
        char[] delimitador = new char[] { '?' };
        public OrderTotal(char delimit)
        {
            delimitador = new char[] { delimit };
        }
        public string GetTotalName(string totalItem)
        {
            string[] delimitado = totalItem.Split(delimitador);
            return delimitado[0];
        }
        public string GetTotalCantidad(string totalItem)
        {
            string[] delimitado = totalItem.Split(delimitador);
            return delimitado[1];
        }
        public string GenerateTotal(string totalName, string price)
        {
            return totalName + delimitador[0] + price;
        }
    }
}
